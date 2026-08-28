using ComplaintBoxAPI.Data;
using ComplaintBoxAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComplaintBoxAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComplaintsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ComplaintsController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/Complaints/submit
        [HttpPost("submit")]
        public async Task<IActionResult> SubmitComplaint([FromBody] SubmitComplaintRequest request)
        {
            if (request.UserId == 0 || request.LevelId == 0 || string.IsNullOrEmpty(request.Description))
                return Ok(new { isSuccess = false, message = "Zaroori fields missing hain" });

            // Complaint Number generate karo - C001, C002
            var count = await _context.Complaints.CountAsync();
            var complaintNumber = $"C{(count + 1):D3}";

            // Complaint save karo
            var complaint = new Complaint
            {
                ComplaintNumber = complaintNumber,
                UserId = request.UserId,
                LevelId = request.LevelId,
                SubLevelId = request.SubLevelId,  

                Title = request.Title ?? request.Description.Substring(0, Math.Min(50, request.Description.Length)),
                Description = request.Description,
                Location = request.Location,
                CurrentStatus = "submitted",

                Priority = request.Priority ?? "medium",
                ReportedDate = DateTime.Now,
                IsAnonymous = request.IsAnonymous
            };

            // Duplicate check - same user, same level, same sublevel, last 24 hours
            //var recentDuplicate = await _context.Complaints
            //    .Where(c => c.UserId == request.UserId
            //             && c.LevelId == request.LevelId
            //             && c.SubLevelId == request.SubLevelId
            //             && c.Location == request.Location
            //             && c.ReportedDate >= DateTime.Now.AddHours(-24)
            //             && c.CurrentStatus != "rejected")
            //    .FirstOrDefaultAsync();

            //if (recentDuplicate != null)
            //    return Ok(new
            //    {
            //        isSuccess = false,
            //        message = $"Aapne is category mein 24 ghante mein pehle hi complaint submit ki hai. (#{recentDuplicate.ComplaintNumber})"
            //    });


            _context.Complaints.Add(complaint);
            await _context.SaveChangesAsync();


            // Auto routing - category ke hisaab se committee assign karo
            var assignedCommittee = await _context.Committees
                .FirstOrDefaultAsync(c => c.LevelId == complaint.LevelId && c.IsActive == true);

            if (assignedCommittee != null)
            {
                complaint.AssignedCommitteeId = assignedCommittee.CommitteeId;
                complaint.CurrentStatus = "under_review"; // auto under review

                // Status history update karo
                var routingHistory = new ComplaintStatusHistory
                {
                    ComplaintId = complaint.ComplaintId,
                    Status = "under_review",
                    Comments = $"Auto-assigned to {assignedCommittee.CommitteeName}",
                    ActionByUserId = request.UserId,
                    ActionDate = DateTime.Now
                };
                _context.ComplaintStatusHistories.Add(routingHistory);
                await _context.SaveChangesAsync();
            }

            // Status History mein add karo
            var history = new ComplaintStatusHistory
            {
                ComplaintId = complaint.ComplaintId,
                Status = "submitted",
                Comments = "Complaint submitted",
                ActionByUserId = request.UserId,
                ActionDate = DateTime.Now
            };
            _context.ComplaintStatusHistories.Add(history);

            // Involved Students save karo
            if (request.InvolvedStudents != null && request.InvolvedStudents.Count > 0)
            {
                foreach (var student in request.InvolvedStudents)
                {
                    if (!string.IsNullOrEmpty(student.RegistrationNumber))
                    {
                        var involved = new ComplaintInvolvedStudent
                        {
                            ComplaintId = complaint.ComplaintId,
                            RegistrationNumber = student.RegistrationNumber,
                            StudentName = student.StudentName,
                            CreatedAt = DateTime.Now
                        };
                        _context.ComplaintInvolvedStudents.Add(involved);
                    }
                }
            }
            await _context.SaveChangesAsync();


            // --------------------------------------------------------  for picture upload base64
            if (!string.IsNullOrEmpty(request.EvidenceImageBase64))
            {
                var evidence = new ComplaintEvidence
                {
                    ComplaintId = complaint.ComplaintId,
                    FileName = $"evidence_{complaint.ComplaintNumber}.jpg",
                    FilePath = request.EvidenceImageBase64,
                    FileType = "image/jpeg",
                    UploadedAt = DateTime.Now
                };
                _context.ComplaintEvidences.Add(evidence);
                await _context.SaveChangesAsync();
            }

            // --------------------------------------------------------
            return Ok(new
            {
                isSuccess = true,
                message = "Complaint submitted successfully",
                complaintId = complaint.ComplaintId,
                complaintNumber = complaint.ComplaintNumber
            });
        }

        // GET: api/Complaints/student/{userId}
        [HttpGet("student/{userId}")]
        public async Task<IActionResult> GetStudentComplaints(int userId)
        {
            var complaints = await _context.Complaints
                .Include(c => c.Level)
                    .Include(c => c.SubLevel)  // ← ADD

                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.ReportedDate)
                .Select(c => new
                {
                    complaintId = c.ComplaintId,
                    complaintNumber = c.ComplaintNumber,
                    title = c.Title,
                    description = c.Description,
                    location = c.Location,
                    currentStatus = c.CurrentStatus,
                    priority = c.Priority,
                    reportedDate = c.ReportedDate.ToString("yyyy-MM-dd"),
                    categoryName = c.Level.LevelName
                })
                .ToListAsync();

            return Ok(new { isSuccess = true, complaints });
        }

        // GET: api/Complaints/detail/{complaintId}
        [HttpGet("detail/{complaintId}")]
        public async Task<IActionResult> GetComplaintDetail(int complaintId, [FromQuery] bool isAdmin = false)
        {
            var complaint = await _context.Complaints
                .Include(c => c.Level)
                    .Include(c => c.SubLevel)  // ← ADD
                .Include(c => c.User)
                .Where(c => c.ComplaintId == complaintId)
                .FirstOrDefaultAsync();

            if (complaint == null)
                return Ok(new { isSuccess = false, message = "Complaint not found" });

            // Status history
            var history = await _context.ComplaintStatusHistories
                .Where(h => h.ComplaintId == complaintId)
                .OrderBy(h => h.ActionDate)
                .Select(h => new
                {
                    status = h.Status,
                    comments = h.Comments,
                    actionDate = h.ActionDate.ToString("yyyy-MM-dd")
                })
                .ToListAsync();

            // Feedback
            var feedback = await _context.ComplaintFeedbacks
                .Where(f => f.ComplaintId == complaintId)
                .Select(f => new
                {
                    feedbackText = f.FeedbackText,
                    rating = f.Rating,
                    submittedAt = f.SubmittedAt.ToString("yyyy-MM-dd")
                })
                .FirstOrDefaultAsync();

            // Involved students
            var involvedStudents = await _context.ComplaintInvolvedStudents
                .Where(i => i.ComplaintId == complaintId)
                .Select(i => new
                {
                    registrationNumber = i.RegistrationNumber,
                    studentName = i.StudentName
                })
                .ToListAsync();

            // GetComplaintDetail mein involvedStudents ke baad add karo:
            var evidence = await _context.ComplaintEvidences
                .Where(e => e.ComplaintId == complaintId)
                .Select(e => new { evidenceImageBase64 = e.FilePath })
                .FirstOrDefaultAsync();


            return Ok(new
            {
                isSuccess = true,
                complaintId = complaint.ComplaintId,
                complaintNumber = complaint.ComplaintNumber,
                title = complaint.Title,
                description = complaint.Description,
                location = complaint.Location,
                currentStatus = complaint.CurrentStatus,
                priority = complaint.Priority,
                reportedDate = complaint.ReportedDate.ToString("yyyy-MM-dd"),
                categoryName = complaint.Level?.LevelName,

                //studentName = $"{complaint.User?.FirstName} {complaint.User?.LastName}",
                //studentId = complaint.User?.RegistrationNumber,

                studentName = (complaint.IsAnonymous && !isAdmin)
    ? "Anonymous"
    : $"{complaint.User?.FirstName} {complaint.User?.LastName}",

                studentId = (complaint.IsAnonymous && !isAdmin)
    ? "Hidden"
    : complaint.User?.RegistrationNumber,

                // Is complaint anonymous hai ya nahi — admin ko pata ho
                isAnonymous = complaint.IsAnonymous,


                // Admin ko original naam bhi alag se do
                actualStudentName = isAdmin
            ? $"{complaint.User?.FirstName} {complaint.User?.LastName}"
            : null,


                statusHistory = history,
                feedback = feedback,
                involvedStudents = involvedStudents,

                evidenceImageBase64 = evidence?.evidenceImageBase64,

                studentUserId = complaint.User?.UserId,

                // ComplaintsController - GetComplaintDetail return Ok mein add karo
                subLevelName = complaint.SubLevel?.SubLevelName,

            });
        }

        // GET: api/Complaints/check-escalations 
        [HttpGet("check-escalations")]
        public async Task<IActionResult> CheckEscalations()
        {
            var cutoffDate = DateTime.Now.AddDays(-10);

            var escalated = await _context.Complaints
            .Where(c => c.CurrentStatus == "under_review"
            && c.ReportedDate < cutoffDate)
            .ToListAsync();
            foreach (var complaint in escalated)
            {
                complaint.CurrentStatus = "escalated";
                var history = new ComplaintStatusHistory
                {
                    ComplaintId = complaint.ComplaintId,
                    Status = "escalated",
                    Comments = "Auto-escalated: unresolved for too long",
                    ActionByUserId = complaint.UserId, // system 
                    ActionDate = DateTime.Now
                };
                _context.ComplaintStatusHistories.Add(history);
            }
            await _context.SaveChangesAsync();
            return Ok(new
            {
                isSuccess = true,
                escalatedCount = escalated.Count
            });
        }
        // GET: api/Complaints/escalated 
        [HttpGet("escalated")]
        public async Task<IActionResult> GetEscalated()
        {
            var complaints = await _context.Complaints
            .Include(c => c.Level)
            .Include(c => c.User)
            .Where(c => c.CurrentStatus == "escalated")
            .OrderByDescending(c => c.ReportedDate)
            .Select(c => new
            {
                complaintId = c.ComplaintId,
                complaintNumber = c.ComplaintNumber,
                description = c.Description,
                location = c.Location,
                currentStatus = c.CurrentStatus,
                priority = c.Priority,
                reportedDate = c.ReportedDate.ToString("yyyy-MM-dd"),
                categoryName = c.Level.LevelName,
                studentName = $"{c.User.FirstName} {c.User.LastName}",
            })
            .ToListAsync();
            return Ok(new { isSuccess = true, complaints });
        }
    }

    // Request Models
    public class SubmitComplaintRequest
    {
        public int UserId { get; set; }
        public int LevelId { get; set; }

        public int? SubLevelId { get; set; }  // ← ADD

        public string? Title { get; set; }
        public string Description { get; set; }
        public string? Location { get; set; }
        public bool IsAnonymous { get; set; } = false;
        public List<InvolvedStudentRequest>? InvolvedStudents { get; set; }

        public string? EvidenceImageBase64 { get; set; }

        public string Priority { get; set; } = "medium"; 

    }

    public class InvolvedStudentRequest
    {
        public string RegistrationNumber { get; set; }
        public string? StudentName { get; set; }
    }
}