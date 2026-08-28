using ComplaintBoxAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace ComplaintBoxAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;
        public StudentController(AppDbContext context)
        {
            _context = context;
        } 
        // GET: api/Student/genuineness-score/{userId} 
        [HttpGet("genuineness-score/{userId}")]
        public async Task<IActionResult> GetGenuinenessScore(int userId)
        {
            var complaints = await _context.Complaints
            .Where(c => c.UserId == userId)
            .ToListAsync();
            if (!complaints.Any())
                return Ok(new
                {
                    isSuccess = true,
                    score = 100,
                    label = "New User",
                    color = "grey",
                    total = 0,
                    resolved = 0,
                    rejected = 0,
                    avgRating = 0.0
                });
            int total = complaints.Count;
            int resolved = complaints.Count(c => c.CurrentStatus ==
            "resolved");
            int rejected = complaints.Count(c => c.CurrentStatus ==
            "rejected");
            int underReview = complaints.Count(c => c.CurrentStatus ==
"under_review");

            // Average rating from feedback 
            var feedbacks = await _context.ComplaintFeedbacks
                .Where(f => complaints.Select(c =>
c.ComplaintId).Contains(f.ComplaintId))
                .ToListAsync();

            double avgRating = (double)(feedbacks.Any()? feedbacks.Average(f => f.Rating) : 3.0); // default neutral rating 

            // Spam check - complaints per month 
            var firstComplaint = complaints.Min(c => c.ReportedDate);
            double months = Math.Max(1, (DateTime.Now -
firstComplaint).TotalDays / 30);
            double complaintsPerMonth = total / months;
            double spamPenalty = complaintsPerMonth > 5 ? 20 :
complaintsPerMonth > 3 ? 10 : 0;

            // Score calculate karo 
            double resolvedScore = total > 0 ? (double)resolved / total * 40: 0;
            double ratingScore = (avgRating / 5.0) * 20;
            double rejectedPenalty = total > 0 ? (double)rejected / total * 20 : 0;

            double rawScore = resolvedScore + ratingScore - rejectedPenalty - spamPenalty;
            int score = (int)Math.Max(0, Math.Min(100, rawScore + 40)); // base 40
        
            // Label aur color 
            string label;
            string color;
            if (score >= 80) { label = "Highly Genuine"; color = "green"; }
            else if (score >= 60) { label = "Genuine"; color = "blue"; }
            else if (score >= 40) { label = "Moderate"; color = "orange"; }
            else { label = "Low Credibility"; color = "red"; }

            return Ok(new
            {
                isSuccess = true,
                score,
                label,
                color,
                total,
                resolved,
                rejected,
                underReview,
                avgRating = Math.Round(avgRating, 1)
            });
        }

        // GET: api/Student/history/{userId} 
        [HttpGet("history/{userId}")]
        public async Task<IActionResult> GetStudentHistory(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return Ok(new { isSuccess = false, message = "Student not found" });
            var complaints = await _context.Complaints
            .Include(c => c.Level)
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.ReportedDate)
            .Select(c => new
            {
                complaintId = c.ComplaintId,
                complaintNumber = c.ComplaintNumber,
                description = c.Description,
                categoryName = c.Level.LevelName,
                currentStatus = c.CurrentStatus,
                priority = c.Priority,
                reportedDate = c.ReportedDate.ToString("yyyy-MM-dd"),
            })
            .ToListAsync();
            return Ok(new
            {
                isSuccess = true,
                studentName = $"{user.FirstName} {user.LastName}",
                studentId = user.RegistrationNumber,
                totalComplaints = complaints.Count,
                complaints
            });
        }

        // GET: api/Student/dashboard-stats/{userId}
        [HttpGet("dashboard-stats/{userId}")]
        public async Task<IActionResult> GetDashboardStats(int userId)
        {
            var complaints = await _context.Complaints
                .Where(c => c.UserId == userId)
                .ToListAsync();

            return Ok(new
            {
                isSuccess = true,
                total = complaints.Count,
                resolved = complaints.Count(c => c.CurrentStatus == "resolved"),
                underReview = complaints.Count(c => c.CurrentStatus == "under_review"),
                submitted = complaints.Count(c => c.CurrentStatus == "submitted"),
                rejected = complaints.Count(c => c.CurrentStatus == "rejected"),
            });
        }

        // GET: api/Student/history/{userId} 
        [HttpGet("hist")]
        public async Task<IActionResult> GetStudent(int userId)
        {
            //var user = await _context.Users.FindAsync(userId);
            //if (user == null)
            //    return Ok(new { isSuccess = false, message = "Student not found" });
                
            var complaints = await _context.Complaints
            .Include(c => c.Level)
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.ReportedDate)
            .Select(c => new
            {
                complaintId = c.ComplaintId,
                complaintNumber = c.ComplaintNumber,
                description = c.Description,
                categoryName = c.Level.LevelName,
                currentStatus = c.CurrentStatus,
                priority = c.Priority,
                reportedDate = c.ReportedDate.ToString("yyyy-MM-dd"),
            })
            .ToListAsync();

            return Ok(GetStudent);

            //return Ok(new
            //{
            //    isSuccess = true,
            //    studentName = $"{user.FirstName} {user.LastName}",
            //    studentId = user.RegistrationNumber,
            //    totalComplaints = complaints.Count,
            //    complaints
            //});
        }

    }

}