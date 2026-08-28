//using ComplaintBoxAPI.Data;
//using ComplaintBoxAPI.Models;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace ComplaintBoxAPI.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class CommitteeController : ControllerBase
//    {
//        private readonly AppDbContext _context;
//        public CommitteeController(AppDbContext context)
//        {
//            _context = context;
//        }


//        [HttpGet("complaints/{userId}")]
//        public async Task<IActionResult> GetAllComplaints(int userId)
//        {
//            var committee = await _context.Committees
//                .FirstOrDefaultAsync(c => c.UserId == userId && c.IsActive == true);

//            IQueryable<Complaint> query = _context.Complaints
//                .Include(c => c.Level)
//                .Include(c => c.User);

//            if (committee != null && committee.LevelId != null)
//            {
//                query = query.Where(c => c.LevelId == committee.LevelId);
//            }

//            var complaints = await query
//                .OrderByDescending(c => c.ReportedDate)

//                // complaints select ke andar score bhi add karo 
//                .Select(c => new
//                {
//                    complaintId = c.ComplaintId,
//                    complaintNumber = c.ComplaintNumber,
//                    description = c.Description,
//                    location = c.Location,
//                    currentStatus = c.CurrentStatus,
//                    priority = c.Priority,
//                    reportedDate = c.ReportedDate.ToString("yyyy-MM-dd"),
//                    categoryName = c.Level.LevelName,
//                    studentName = $"{c.User.FirstName} {c.User.LastName}",
//                    studentId = c.User.RegistrationNumber,

//                    studentUserId = c.User.UserId,  // ← add karo 

//                })
//                .ToListAsync();

//            return Ok(new
//            {
//                isSuccess = true,
//                complaints,
//                assignedCategory = committee?.LevelId != null
//                    ? (await _context.ComplaintLevels.FindAsync(committee.LevelId))?.LevelName
//                    : "All Categories"
//            });
//        }




//        // PUT: api/Committee/update-status
//        [HttpPut("update-status")]
//        public async Task<IActionResult> UpdateStatus([FromBody] UpdateStatusRequest request)
//        {
//            var complaint = await _context.Complaints.FindAsync(request.ComplaintId);
//            if (complaint == null)
//                return Ok(new { isSuccess = false, message = "Complaint not found" });

//            complaint.CurrentStatus = request.NewStatus;

//            // Status history mein add karo
//            var history = new ComplaintStatusHistory
//            {
//                ComplaintId = request.ComplaintId,
//                Status = request.NewStatus,
//                Comments = request.Comments ?? $"Status updated to {request.NewStatus}",
//                ActionByUserId = request.CommitteeUserId,
//                ActionDate = DateTime.Now
//            };
//            _context.ComplaintStatusHistories.Add(history);

//            await _context.SaveChangesAsync();

//            return Ok(new { isSuccess = true, message = "Status updated successfully" });
//        }

//        // POST: api/Committee/add-feedback
//        [HttpPost("add-feedback")]
//        public async Task<IActionResult> AddFeedback([FromBody] AddFeedbackRequest request)
//        {
//            var complaint = await _context.Complaints.FindAsync(request.ComplaintId);
//            if (complaint == null)
//                return Ok(new { isSuccess = false, message = "Complaint not found" });

//            // Existing feedback check karo
//            var existingFeedback = await _context.ComplaintFeedbacks
//                .FirstOrDefaultAsync(f => f.ComplaintId == request.ComplaintId);

//            if (existingFeedback != null)
//            {
//                // Update karo
//                existingFeedback.FeedbackText = request.FeedbackText;
//                existingFeedback.Rating = request.Rating;
//                existingFeedback.SubmittedAt = DateTime.Now;
//            }
//            else
//            {
//                // Naya add karo
//                var feedback = new ComplaintFeedback
//                {
//                    ComplaintId = request.ComplaintId,
//                    FeedbackText = request.FeedbackText,
//                    Rating = request.Rating,
//                    GivenByUserId = request.CommitteeUserId,
//                    SubmittedAt = DateTime.Now
//                };
//                _context.ComplaintFeedbacks.Add(feedback);
//            }

//            await _context.SaveChangesAsync();
//            return Ok(new { isSuccess = true, message = "Feedback submitted successfully" });
//        }



//    } // 

//    public class UpdateStatusRequest
//    {
//        public int ComplaintId { get; set; }
//        public string NewStatus { get; set; }
//        public string? Comments { get; set; }
//        public int CommitteeUserId { get; set; }
//    }

//    public class AddFeedbackRequest
//    {
//        public int ComplaintId { get; set; }
//        public string FeedbackText { get; set; }
//        public int Rating { get; set; }
//        public int CommitteeUserId { get; set; }
//    }
//}

// agr test karne k baad sahi na chala to neecche wala remove kar k uppr wala apply karna ha.


using ComplaintBoxAPI.Data;
using ComplaintBoxAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComplaintBoxAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommitteeController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CommitteeController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("complaints/{userId}")]
        public async Task<IActionResult> GetAllComplaints(int userId)
        {
            var committee = await _context.Committees
                .FirstOrDefaultAsync(c => c.UserId == userId && c.IsActive == true);

            IQueryable<Complaint> query = _context.Complaints
                .Include(c => c.Level)
                .Include(c => c.User);

            if (committee != null && committee.LevelId != null)
            {
                query = query.Where(c => c.LevelId == committee.LevelId);
            }

            var complaints = await query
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
                    studentId = c.User.RegistrationNumber,
                    studentUserId = c.User.UserId,
                })
                .ToListAsync();

            return Ok(new
            {
                isSuccess = true,
                complaints,
                assignedCategory = committee?.LevelId != null
                    ? (await _context.ComplaintLevels.FindAsync(committee.LevelId))?.LevelName
                    : "All Categories"
            });
        }

        [HttpPut("update-status")]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateStatusRequest request)
        {
            var complaint = await _context.Complaints.FindAsync(request.ComplaintId);
            if (complaint == null)
                return Ok(new { isSuccess = false, message = "Complaint not found" });

            complaint.CurrentStatus = request.NewStatus;

            var history = new ComplaintStatusHistory
            {
                ComplaintId = request.ComplaintId,
                Status = request.NewStatus,
                Comments = request.Comments ?? $"Status updated to {request.NewStatus}",
                ActionByUserId = request.CommitteeUserId,
                ActionDate = DateTime.Now
            };
            _context.ComplaintStatusHistories.Add(history);
            await _context.SaveChangesAsync();

            return Ok(new { isSuccess = true, message = "Status updated successfully" });
        }

        [HttpPost("add-feedback")]
        public async Task<IActionResult> AddFeedback([FromBody] AddFeedbackRequest request)
        {
            var complaint = await _context.Complaints.FindAsync(request.ComplaintId);
            if (complaint == null)
                return Ok(new { isSuccess = false, message = "Complaint not found" });

            var existingFeedback = await _context.ComplaintFeedbacks
                .FirstOrDefaultAsync(f => f.ComplaintId == request.ComplaintId);

            if (existingFeedback != null)
            {
                existingFeedback.FeedbackText = request.FeedbackText;
                existingFeedback.Rating = request.Rating;
                existingFeedback.SubmittedAt = DateTime.Now;
            }
            else
            {
                var feedback = new ComplaintFeedback
                {
                    ComplaintId = request.ComplaintId,
                    FeedbackText = request.FeedbackText,
                    Rating = request.Rating,
                    GivenByUserId = request.CommitteeUserId,
                    SubmittedAt = DateTime.Now
                };
                _context.ComplaintFeedbacks.Add(feedback);
            }

            await _context.SaveChangesAsync();
            return Ok(new { isSuccess = true, message = "Feedback submitted successfully" });
        }

        // ── SAME LEVEL TEACHERS ──
        //[HttpGet("level-teachers/{userId}")]
        //public async Task<IActionResult> GetLevelTeachers(int userId)
        //{
        //    // Current user ki committee find karo
        //    var currentCommittee = await _context.Committees
        //        .FirstOrDefaultAsync(c => c.UserId == userId && c.IsActive == true);

        //    if (currentCommittee == null)
        //        return Ok(new { isSuccess = false, message = "Aap kisi committee mein nahi hain" });

        //    // Same LevelId ke doosre active committee members
        //    var teachers = await _context.Committees
        //        .Include(c => c.User)
        //        .Where(c => c.LevelId == currentCommittee.LevelId
        //                 && c.UserId != userId
        //                 && c.IsActive == true
        //                 && c.User != null
        //                 && c.User.IsActive == true)
        //        .Select(c => new
        //        {
        //            userId = c.User!.UserId,
        //            fullName = $"{c.User.FirstName} {c.User.LastName}",
        //            email = c.User.Email,
        //            department = c.User.Department,
        //            committeeId = c.CommitteeId
        //        })
        //        .ToListAsync();

        //    return Ok(new
        //    {
        //        isSuccess = true,
        //        teachers,
        //        levelId = currentCommittee.LevelId
        //    });
        //}


        // GET: api/Committee/all-committee-teachers/{userId}
        //[HttpGet("all-committee-teachers/{userId}")]
        //public async Task<IActionResult> GetAllCommitteeTeachers(int userId)
        //{
        //    // Sirf current user ko exclude karo — baaki sab committee members dikhao
        //    var teachers = await _context.Users
        //        .Where(u => u.UserId != userId
        //                 && u.UserType == "committee_member"
        //                 && u.IsCommitteeMember == true
        //                 && u.IsActive == true)
        //        .Select(u => new
        //        {
        //            userId = u.UserId,
        //            fullName = $"{u.FirstName} {u.LastName}",
        //            email = u.Email,
        //            department = u.Department ?? "N/A",
        //            // Us teacher ki assigned category bhi dikhao
        //            assignedCategory = _context.Committees
        //                .Where(c => c.UserId == u.UserId && c.IsActive == true)
        //                .Join(_context.ComplaintLevels,
        //                    c => c.LevelId,
        //                    l => l.LevelId,
        //                    (c, l) => l.LevelName)
        //                .FirstOrDefault() ?? "Unassigned"
        //        })
        //        .ToListAsync();

        //    return Ok(new { isSuccess = true, teachers });
        //}

        [HttpGet("all-committee-teachers/{userId}")]
        public async Task<IActionResult> GetAllCommitteeTeachers(int userId)
        {
            // committee_member AND teacher AND committee — sab include karo
            var teachers = await _context.Users
                .Where(u => u.UserId != userId
                         && (u.UserType == "committee_member"
                             || u.UserType == "teacher"
                             || u.UserType == "committee")
                         && u.IsActive == true)
                .Select(u => new
                {
                    userId = u.UserId,
                    fullName = $"{u.FirstName} {u.LastName}",
                    email = u.Email,
                    department = u.Department ?? "N/A",
                    isCommitteeMember = u.IsCommitteeMember,
                    assignedCategory = _context.Committees
                        .Where(c => c.UserId == u.UserId && c.IsActive == true)
                        .Join(_context.ComplaintLevels,
                            c => c.LevelId,
                            l => l.LevelId,
                            (c, l) => l.LevelName)
                        .FirstOrDefault() ?? "No Category"
                })
                .ToListAsync();

            return Ok(new { isSuccess = true, teachers });
        }


        // ── TRANSFER COMPLAINT ──
        //    [HttpPost("transfer-complaint")]
        //    public async Task<IActionResult> TransferComplaint([FromBody] TransferRequest request)
        //    {
        //        var complaint = await _context.Complaints.FindAsync(request.ComplaintId);
        //        if (complaint == null)
        //            return Ok(new { isSuccess = false, message = "Complaint not found" });

        //        // To user ki committee find karo
        //        var newCommittee = await _context.Committees
        //            .FirstOrDefaultAsync(c => c.UserId == request.ToUserId && c.IsActive == true);

        //        if (newCommittee != null)
        //        {
        //            complaint.AssignedCommitteeId = newCommittee.CommitteeId;
        //        }

        //        var fromUser = await _context.Users.FindAsync(request.FromUserId);
        //        var toUser = await _context.Users.FindAsync(request.ToUserId);

        //        var history = new ComplaintStatusHistory
        //        {
        //            ComplaintId = request.ComplaintId,
        //            Status = complaint.CurrentStatus,
        //            Comments = $"Transferred from {fromUser?.FirstName} {fromUser?.LastName} to {toUser?.FirstName} {toUser?.LastName}. Reason: {request.Reason}",
        //            ActionByUserId = request.FromUserId,
        //            ActionDate = DateTime.Now
        //        };
        //        _context.ComplaintStatusHistories.Add(history);
        //        await _context.SaveChangesAsync();

        //        return Ok(new { isSuccess = true, message = "Complaint transferred successfully" });
        //    }


        [HttpPost("transfer-complaint")]
        public async Task<IActionResult> TransferComplaint([FromBody] TransferRequest request)
        {
            var complaint = await _context.Complaints.FindAsync(request.ComplaintId);
            if (complaint == null)
                return Ok(new { isSuccess = false, message = "Complaint not found" });

            // To user ki committee find karo
            var newCommittee = await _context.Committees
                .FirstOrDefaultAsync(c => c.UserId == request.ToUserId && c.IsActive == true);

            if (newCommittee != null)
            {
                complaint.AssignedCommitteeId = newCommittee.CommitteeId;
                // ← YEH ZAROORI HAI — LevelId bhi update karo
                complaint.LevelId = newCommittee.LevelId ?? complaint.LevelId;
            }
            else
            {
                // Agar to user ki committee nahi hai — sirf AssignedCommitteeId update karo
                // Aur ek temporary committee banao
                complaint.AssignedCommitteeId = null;
            }

            var fromUser = await _context.Users.FindAsync(request.FromUserId);
            var toUser = await _context.Users.FindAsync(request.ToUserId);

            var history = new ComplaintStatusHistory
            {
                ComplaintId = request.ComplaintId,
                Status = complaint.CurrentStatus,
                Comments = string.IsNullOrEmpty(request.Reason)
                    ? $"Transferred from {fromUser?.FirstName} {fromUser?.LastName} to {toUser?.FirstName} {toUser?.LastName}"
                    : $"Transferred from {fromUser?.FirstName} {fromUser?.LastName} to {toUser?.FirstName} {toUser?.LastName}. Reason: {request.Reason}",
                ActionByUserId = request.FromUserId,
                ActionDate = DateTime.Now
            };
            _context.ComplaintStatusHistories.Add(history);
            await _context.SaveChangesAsync();

            return Ok(new { isSuccess = true, message = "Complaint transferred successfully" });
        }


        // GET: api/Committee/same-category-teachers/{userId}
        // Current user ki category ke teachers dikhao (non-committee wale bhi)
        [HttpGet("same-category-teachers/{userId}")]
        public async Task<IActionResult> GetSameCategoryTeachers(int userId)
        {
            // Current user ki committee find karo
            var myCommittee = await _context.Committees
                .FirstOrDefaultAsync(c => c.UserId == userId && c.IsActive == true);

            if (myCommittee == null)
                return Ok(new { isSuccess = false, message = "Aap kisi committee mein nahi hain" });

            // Sab teachers/committee_members — current user ke علاوہ
            var teachers = await _context.Users
                .Where(u => u.UserId != userId
                         && (u.UserType == "committee_member"
                             || u.UserType == "teacher"
                             || u.UserType == "committee")
                         && u.IsActive == true)
                .Select(u => new
                {
                    userId = u.UserId,
                    fullName = $"{u.FirstName} {u.LastName}",
                    email = u.Email,
                    department = u.Department ?? "N/A",
                    isCommitteeMember = u.IsCommitteeMember,
                    assignedCategory = _context.Committees
                        .Where(c => c.UserId == u.UserId && c.IsActive == true)
                        .Join(_context.ComplaintLevels,
                            c => c.LevelId,
                            l => l.LevelId,
                            (c, l) => l.LevelName)
                        .FirstOrDefault() ?? "No Category"
                })
                .ToListAsync();

            // My category info
            var myCategory = await _context.ComplaintLevels
                .FindAsync(myCommittee.LevelId);

            return Ok(new
            {
                isSuccess = true,
                teachers,
                myCategory = myCategory?.LevelName,
                myLevelId = myCommittee.LevelId,
                myCommitteeId = myCommittee.CommitteeId
            });
        }

        // POST: api/Committee/assign-role
        // Current user doosre teacher ko apni category assign kare
        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRole([FromBody] AssignRoleRequest request)
        {
            // Current user ki committee find karo
            var myCommittee = await _context.Committees
                .FirstOrDefaultAsync(c => c.UserId == request.FromUserId && c.IsActive == true);

            if (myCommittee == null)
                return Ok(new { isSuccess = false, message = "Aap kisi committee mein nahi hain" });

            var targetUser = await _context.Users.FindAsync(request.ToUserId);
            if (targetUser == null)
                return Ok(new { isSuccess = false, message = "Teacher not found" });

            // Target user ki existing committee check karo
            var existingCommittee = await _context.Committees
                .FirstOrDefaultAsync(c => c.UserId == request.ToUserId && c.IsActive == true);

            if (existingCommittee != null)
            {
                // Update karo — same category assign karo
                existingCommittee.LevelId = myCommittee.LevelId;
            }
            else
            {
                // Naya committee record banao
                var newCommittee = new Committee
                {
                    CommitteeName = $"{targetUser.FirstName} {targetUser.LastName}'s Committee",
                    Description = $"Role assigned by committee member",
                    IsActive = true,
                    LevelId = myCommittee.LevelId,
                    UserId = request.ToUserId,
                    CreatedAt = DateTime.Now
                };
                _context.Committees.Add(newCommittee);
            }

            // IsCommitteeMember true karo
            targetUser.IsCommitteeMember = true;
            await _context.SaveChangesAsync();

            var myCategory = await _context.ComplaintLevels.FindAsync(myCommittee.LevelId);
            var fromUser = await _context.Users.FindAsync(request.FromUserId);

            return Ok(new
            {
                isSuccess = true,
                message = $"{targetUser.FirstName} ko {myCategory?.LevelName} category assign ho gayi"
            });
        }

        // POST: api/Committee/deassign-role
        // Current user doosre teacher se role wapas le
        [HttpPost("deassign-role")]
        public async Task<IActionResult> DeassignRole([FromBody] DeassignRoleRequest request)
        {
            var myCommittee = await _context.Committees
                .FirstOrDefaultAsync(c => c.UserId == request.FromUserId && c.IsActive == true);

            if (myCommittee == null)
                return Ok(new { isSuccess = false, message = "Aap kisi committee mein nahi hain" });

            // Target user ki committee find karo
            var targetCommittee = await _context.Committees
                .FirstOrDefaultAsync(c => c.UserId == request.ToUserId
                                      && c.LevelId == myCommittee.LevelId
                                      && c.IsActive == true);

            if (targetCommittee == null)
                return Ok(new { isSuccess = false, message = "Is teacher ko yeh role assign nahi tha" });

            // Soft delete
            targetCommittee.IsActive = false;

            var targetUser = await _context.Users.FindAsync(request.ToUserId);
            if (targetUser != null)
                targetUser.IsCommitteeMember = false;

            await _context.SaveChangesAsync();

            return Ok(new { isSuccess = true, message = "Role successfully removed" });
        }

        // Request Models — existing classes ke baad add karo
        public class AssignRoleRequest
        {
            public int FromUserId { get; set; }
            public int ToUserId { get; set; }
        }

        public class DeassignRoleRequest
        {
            public int FromUserId { get; set; }
            public int ToUserId { get; set; }
        }


    }



    public class UpdateStatusRequest
    {
        public int ComplaintId { get; set; }
        public string NewStatus { get; set; }
        public string? Comments { get; set; }
        public int CommitteeUserId { get; set; }
    }

    public class AddFeedbackRequest
    {
        public int ComplaintId { get; set; }
        public string FeedbackText { get; set; }
        public int Rating { get; set; }
        public int CommitteeUserId { get; set; }
    }

    public class TransferRequest
    {
        public int ComplaintId { get; set; }
        public int FromUserId { get; set; }
        public int ToUserId { get; set; }
        public string Reason { get; set; }
    }
}