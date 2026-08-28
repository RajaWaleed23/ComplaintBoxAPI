using ComplaintBoxAPI.Data;
using ComplaintBoxAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComplaintBoxAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AdminController(AppDbContext context)    
        {
            _context = context;
        }

        // GET: api/Admin/stats
        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var total = await _context.Complaints.CountAsync();
            var submitted = await _context.Complaints.CountAsync(c => c.CurrentStatus == "submitted");
            var underReview = await _context.Complaints.CountAsync(c => c.CurrentStatus == "under_review");
            var resolved = await _context.Complaints.CountAsync(c => c.CurrentStatus == "resolved");
            var rejected = await _context.Complaints.CountAsync(c => c.CurrentStatus == "rejected");
            var today = await _context.Complaints.CountAsync(c => c.ReportedDate.Date == DateTime.Today);

            return Ok(new
            {
                isSuccess = true,
                total,
                submitted,
                underReview,
                resolved,
                rejected,
                today
            });
        }

        // GET: api/Admin/all-complaints
        [HttpGet("all-complaints")]
        public async Task<IActionResult> GetAllComplaints()
        {
            var complaints = await _context.Complaints
                .Include(c => c.Level)
                .Include(c => c.User)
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

        // GET: api/Admin/category-stats
        [HttpGet("category-stats")]
        public async Task<IActionResult> GetCategoryStats()
        {
            var categories = await _context.ComplaintLevels
                .Where(l => l.IsActive == true)
                .ToListAsync();

            var result = new List<object>();

            foreach (var cat in categories)
            {
                var total = await _context.Complaints.CountAsync(c => c.LevelId == cat.LevelId);
                var resolved = await _context.Complaints.CountAsync(c => c.LevelId == cat.LevelId && c.CurrentStatus == "resolved");
                var pending = await _context.Complaints.CountAsync(c => c.LevelId == cat.LevelId && c.CurrentStatus == "submitted");
                var underReview = await _context.Complaints.CountAsync(c => c.LevelId == cat.LevelId && c.CurrentStatus == "under_review");
                var totalAll = await _context.Complaints.CountAsync();
                var percentage = totalAll > 0 ? (int)Math.Round((double)total / totalAll * 100) : 0;

                result.Add(new
                {
                    levelId = cat.LevelId,
                    name = cat.LevelName,
                    count = total,
                    percentage,
                    resolved,
                    pending,
                    underReview,
                });
            }

            return Ok(new { isSuccess = true, categories = result });
        }

        // GET: api/Admin/category-complaints/{levelId}
        [HttpGet("category-complaints/{levelId}")]
        public async Task<IActionResult> GetCategoryComplaints(int levelId)
        {
            var complaints = await _context.Complaints
                .Include(c => c.Level)
                .Include(c => c.User)
                .Where(c => c.LevelId == levelId)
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

        // GET: api/Admin/users 
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users
            .Select(u => new
            {
                userId = u.UserId,
                username = u.Username,
                email = u.Email,
                fullName = $"{u.FirstName} {u.LastName}",
                userType = u.UserType,
                department = u.Department,
                isActive = u.IsActive,
                isCommitteeMember = u.IsCommitteeMember,
                createdAt = u.CreatedAt.ToString("yyyy-MM-dd"),
                // ← YEH ADD KARO
                assignedCategory = _context.Committees
                .Where(c => c.UserId == u.UserId && c.IsActive == true)
                .Join(_context.ComplaintLevels,
                    c => c.LevelId,
                    l => l.LevelId,
                    (c, l) => l.LevelName)
                .FirstOrDefault()
            })
            .OrderBy(u => u.userType)
            .ToListAsync();
            return Ok(new { isSuccess = true, users });
        }


        // PUT: api/Admin/toggle-user/{userId} 
        [HttpPut("toggle-user/{userId}")]
        public async Task<IActionResult> ToggleUser(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return Ok(new { isSuccess = false, message = "User not found" });
            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();
            return Ok(new
            {
                isSuccess = true,
                message = user.IsActive ? "User activated" : "User deactivated",
                isActive = user.IsActive
            });
        }
        // POST: api/Admin/add-user 
        [HttpPost("add-user")]
        public async Task<IActionResult> AddUser([FromBody] AddUserRequest request)
        {
            // Email already exists check 
            var exists = await _context.Users
            .AnyAsync(u => u.Email == request.Email);
            if (exists)
                return Ok(new
                {
                    isSuccess = false,
                    message = "Email already exists"
                });
            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                Password = request.Password,
                FirstName = request.FirstName,
                LastName = request.LastName,
                UserType = request.UserType,
                Department = request.Department,
                IsActive = true,
                IsCommitteeMember = true,
                CreatedAt = DateTime.Now
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                isSuccess = true,
                message = "User added successfully",
                userId = user.UserId
            });
        }
        // PUT: api/Admin/assign-committee 
        [HttpPut("assign-committee")]
        public async Task<IActionResult> AssignCommittee([FromBody]
AssignCommitteeRequest request)
        {
            var user = await _context.Users.FindAsync(request.UserId);
            if (user == null)
                return Ok(new { isSuccess = false, message = "User not found" });
            // Committee mein add karo 
            var existingCommittee = await _context.Committees
            .FirstOrDefaultAsync(c => c.UserId == request.UserId && c.IsActive ==
            true);
            if (existingCommittee != null)
            {
                existingCommittee.LevelId = request.LevelId;
            }
            else
            {
                var committee = new Committee
                {
                    CommitteeName = $"{user.FirstName} {user.LastName}'s Committee",
                    Description = "Assigned by admin",
                    IsActive = true,
                    LevelId = request.LevelId,
                    UserId = request.UserId,
                    CreatedAt = DateTime.Now
                };
                _context.Committees.Add(committee);
            }
            user.IsCommitteeMember = true;
            await _context.SaveChangesAsync();
            return Ok(new
            {
                isSuccess = true,
                message = "Committee assigned  successfully" 
            }); 
        }

        // POST: api/Admin/add-category
        [HttpPost("add-category")]
        public async Task<IActionResult> AddCategory([FromBody] AddCategoryRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.LevelName))
                return Ok(new { isSuccess = false, message = "Category name zaroori hai" });

            // Duplicate check
            var exists = await _context.ComplaintLevels
                .AnyAsync(l => l.LevelName.ToLower() == request.LevelName.ToLower());
            if (exists)
                return Ok(new { isSuccess = false, message = "Yeh category pehle se exist karti hai" });

            // Category save karo
            var level = new ComplaintLevel
            {
                LevelName = request.LevelName,
                Description = request.Description ?? "",
                IsActive = true
            };
            _context.ComplaintLevels.Add(level);
            await _context.SaveChangesAsync(); // LevelId generate hoga

            // Sub-levels save karo
            if (request.SubLevels != null && request.SubLevels.Count > 0)
            {
                foreach (var sub in request.SubLevels)
                {
                    if (!string.IsNullOrWhiteSpace(sub.SubLevelName))
                    {
                        var subLevel = new ComplaintSubLevel
                        {
                            LevelId = level.LevelId,
                            SubLevelName = sub.SubLevelName.Trim(),
                            Description = sub.Description ?? "",
                            Priority = sub.Priority ?? "medium",
                            IsActive = true
                        };
                        _context.ComplaintSubLevels.Add(subLevel);
                    }
                }
                await _context.SaveChangesAsync();
            }

            return Ok(new
            {
                isSuccess = true,
                message = $"Category '{request.LevelName}' aur {request.SubLevels?.Count ?? 0} sub-levels added!",
                levelId = level.LevelId,
                levelName = level.LevelName
            });
        }

        // PUT: api/Admin/remove-committee/{userId}
        [HttpPut("remove-committee/{userId}")]
        public async Task<IActionResult> RemoveCommittee(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return Ok(new { isSuccess = false, message = "User not found" });

            // Committee record find karo
            var committee = await _context.Committees
                .FirstOrDefaultAsync(c => c.UserId == userId && c.IsActive == true);

            if (committee != null)
            {
                committee.IsActive = false;  // Soft delete
            }

            // User ka IsCommitteeMember false karo
            user.IsCommitteeMember = false;

            await _context.SaveChangesAsync();

            return Ok(new { isSuccess = true, message = $"{user.FirstName} committee se remove ho gaye" });
        }

        [HttpGet("committee-performance")]
        public async Task<IActionResult> GetCommitteePerformance()
        {
            // Sab active committee members
            var committeeMembers = await _context.Users
                .Where(u => (u.UserType == "committee_member"
                          || u.UserType == "teacher"
                          || u.UserType == "committee")
                         && u.IsCommitteeMember == true
                         && u.IsActive == true)
                .ToListAsync();

            var result = new List<object>();

            foreach (var member in committeeMembers)
            {
                var committee = await _context.Committees
                    .FirstOrDefaultAsync(c => c.UserId == member.UserId && c.IsActive == true);

                if (committee == null) continue;

                var complaints = await _context.Complaints
                    .Where(c => c.AssignedCommitteeId == committee.CommitteeId)
                    .ToListAsync();

                int total = complaints.Count;
                int resolved = complaints.Count(c => c.CurrentStatus == "resolved");
                int rejected = complaints.Count(c => c.CurrentStatus == "rejected");
                int pending = complaints.Count(c =>
                    c.CurrentStatus == "submitted" ||
                    c.CurrentStatus == "under_review");
                int escalated = complaints.Count(c => c.CurrentStatus == "escalated");

                double resolutionRate = total > 0
                    ? Math.Round((double)resolved / total * 100, 1) : 0;

                string badge = resolutionRate >= 80 ? "Top Performer ⭐" :
                               resolutionRate >= 50 ? "Good 👍" :
                               total > 0 ? "Needs Improvement" : "No Data";

                var feedbacks = await _context.ComplaintFeedbacks
                    .Where(f => complaints.Select(c => c.ComplaintId).Contains(f.ComplaintId))
                    .ToListAsync();

                double avgRating = feedbacks.Any()
                    ? Math.Round((double)feedbacks.Average(f => f.Rating), 1) : 0;

                var assignedCategory = await _context.ComplaintLevels
                    .FindAsync(committee.LevelId);

                result.Add(new
                {
                    userId = member.UserId,
                    name = $"{member.FirstName} {member.LastName}",
                    email = member.Email,
                    department = member.Department ?? "N/A",
                    assignedCategory = assignedCategory?.LevelName ?? "N/A",
                    total,
                    resolved,
                    rejected,
                    pending,
                    escalated,
                    resolutionRate,
                    avgRating,
                    badge,
                    badgeColor = resolutionRate >= 80 ? "green" :
                                 resolutionRate >= 50 ? "blue" :
                                 total > 0 ? "red" : "grey"
                });
            }

            var sorted = result
                .OrderByDescending(r => ((dynamic)r).resolutionRate)
                .ToList();

            return Ok(new { isSuccess = true, members = sorted });
        }

        [HttpGet("allstudents")]
        public async Task<IActionResult> GetAllStudents()
        {
            // Sab active committee members
            var StudentMembers = await _context.Users
                .Where(u => (u.UserType == "student")
                         && u.IsActive == true)
                .ToListAsync();

            var result = new List<object>();

            foreach (var member in StudentMembers)
            {
                var std = await _context.Users
                    .FirstOrDefaultAsync(c => c.UserId == member.UserId && c.IsActive == true);

                if (std == null) continue;

                var complaints = await _context.Complaints
                    .Where(c => c.UserId == std.UserId)
                    .ToListAsync();

                int total = complaints.Count;
                int resolved = complaints.Count(c => c.CurrentStatus == "resolved");
                int rejected = complaints.Count(c => c.CurrentStatus == "rejected");
                int pending = complaints.Count(c =>
                    c.CurrentStatus == "submitted" ||
                    c.CurrentStatus == "under_review");
                int escalated = complaints.Count(c => c.CurrentStatus == "escalated");

                double resolutionRate = total > 0
                    ? Math.Round((double)resolved / total * 100, 1) : 0;

                string badge = resolutionRate >= 80 ? "Top Performer ⭐" :
                               resolutionRate >= 50 ? "Good 👍" :
                               total > 0 ? "Needs Improvement" : "No Data";

                var feedbacks = await _context.ComplaintFeedbacks
                    .Where(f => complaints.Select(c => c.ComplaintId).Contains(f.ComplaintId))
                    .ToListAsync();

                double avgRating = feedbacks.Any()
                    ? Math.Round((double)feedbacks.Average(f => f.Rating), 1) : 0;

                //var assignedCategory = await _context.ComplaintLevels
                //    .FindAsync(std.LevelId);

                result.Add(new
                {
                    userId = member.UserId,
                    name = $"{member.FirstName} {member.LastName}",
                    email = member.Email,
                    department = member.Department ?? "N/A",
                    //assignedCategory = assignedCategory?.LevelName ?? "N/A",
                    total,
                    resolved,
                    rejected,
                    pending,
                    escalated,
                    resolutionRate,
                    avgRating,
                    badge,
                    badgeColor = resolutionRate >= 80 ? "green" :
                                 resolutionRate >= 50 ? "blue" :
                                 total > 0 ? "red" : "grey"
                });
            }

            var sorted = result
                .OrderByDescending(r => ((dynamic)r).resolutionRate)
                .ToList();

            return Ok(new { isSuccess = true, members = sorted });
        }

        /// //////////////////// resolved complaints

        [HttpGet("resolved")]
        public async Task<IActionResult> GetResolved()
        {
            // Sab active committee members
            var StudentMembers = await _context.Users
                .Where(u => (u.UserType == "student")
                         && u.IsActive == true)
                .ToListAsync();

            var result = new List<object>();

            foreach (var member in StudentMembers)
            {
                var std = await _context.Users
                    .FirstOrDefaultAsync(c => c.UserId == member.UserId && c.IsActive == true);

                if (std == null) continue;

                var complaints = await _context.Complaints
                    .Where(c => c.UserId == std.UserId)
                    .ToListAsync();

                int total = complaints.Count;
                int resolved = complaints.Count(c => c.CurrentStatus == "resolved");

                double resolutionRate = total > 0
                    ? Math.Round((double)resolved / total * 100, 1) : 0;

                string badge = resolutionRate >= 80 ? "Top Performer ⭐" :
                               resolutionRate >= 50 ? "Good 👍" :
                               total > 0 ? "Needs Improvement" : "No Data";

                var feedbacks = await _context.ComplaintFeedbacks
                    .Where(f => complaints.Select(c => c.ComplaintId).Contains(f.ComplaintId))
                    .ToListAsync();

                double avgRating = feedbacks.Any()
                    ? Math.Round((double)feedbacks.Average(f => f.Rating), 1) : 0;

                //var assignedCategory = await _context.ComplaintLevels
                //    .FindAsync(std.LevelId);

                result.Add(new
                {
                    userId = member.UserId,
                    name = $"{member.FirstName} {member.LastName}",
                    email = member.Email,
                    department = member.Department ?? "N/A",
                    //assignedCategory = assignedCategory?.LevelName ?? "N/A",
                    total,
                    resolved,
                    //rejected,
                    //pending,
                    //escalated,
                    resolutionRate,
                    avgRating,
                    badge,
                    badgeColor = resolutionRate >= 80 ? "green" :
                                 resolutionRate >= 50 ? "blue" :
                                 total > 0 ? "red" : "grey"
                });
            }

            var sorted = result
                .OrderByDescending(r => ((dynamic)r).resolutionRate)
                .ToList();

            //var topfive = new List<object>();

            //for(int i=0;i<5; i++)
            //{
            //    topfive[i] = sorted;
            //}

            return Ok(new { isSuccess = true, members = sorted });
        }


        // Rejected

        [HttpGet("rejected")]
        public async Task<IActionResult> GetRejected()
        {
            // Sab active committee members
            var StudentMembers = await _context.Users
                .Where(u => (u.UserType == "student")
                         && u.IsActive == true)
                .ToListAsync();

            var result = new List<object>();

            foreach (var member in StudentMembers)
            {
                var std = await _context.Users
                    .FirstOrDefaultAsync(c => c.UserId == member.UserId && c.IsActive == true);

                if (std == null) continue;

                var complaints = await _context.Complaints
                    .Where(c => c.UserId == std.UserId)
                    .ToListAsync();

                int total = complaints.Count;
            int rejected = complaints.Count(c => c.CurrentStatus == "rejected");

                double resolutionRate = total > 0
                    ? Math.Round((double)rejected / total * 100, 1) : 0;

                string badge = resolutionRate >= 80 ? "Top Performer ⭐" :
                               resolutionRate >= 50 ? "Good 👍" :
                               total > 0 ? "Needs Improvement" : "No Data";

                var feedbacks = await _context.ComplaintFeedbacks
                    .Where(f => complaints.Select(c => c.ComplaintId).Contains(f.ComplaintId))
                    .ToListAsync();

                double avgRating = feedbacks.Any()
                    ? Math.Round((double)feedbacks.Average(f => f.Rating), 1) : 0;

                //var assignedCategory = await _context.ComplaintLevels
                //    .FindAsync(std.LevelId);

                result.Add(new
                {
                    userId = member.UserId,
                    name = $"{member.FirstName} {member.LastName}",
                    email = member.Email,
                    department = member.Department ?? "N/A",
                    //assignedCategory = assignedCategory?.LevelName ?? "N/A",
                    total,
                    //resolved,
                    rejected,
                    //pending,
                    //escalated,
                    resolutionRate,
                    avgRating,
                    badge,
                    badgeColor = resolutionRate >= 80 ? "green" :
                                 resolutionRate >= 50 ? "blue" :
                                 total > 0 ? "red" : "grey"
                });
            }

            var sorted = result.OrderByDescending(r => ((dynamic)r).resolutionRate)
                .ToList();

            return Ok(new { isSuccess = true, members = sorted });
        }



        // Request Models
        public class AddCategoryRequest
        {
            public string LevelName { get; set; }
            public string? Description { get; set; }
            public List<SubLevelRequest>? SubLevels { get; set; }
        }

        public class SubLevelRequest
        {
            public string SubLevelName { get; set; }
            public string? Description { get; set; }
            public string? Priority { get; set; } = "medium";
        }


        // Request Models 
        public class AddUserRequest
        {
            public string Username { get; set; }
            public string Email { get; set; }
            public string Password { get; set; }
            public string? FirstName { get; set; }
            public string? LastName { get; set; }
            public string UserType { get; set; }    
            public string? Department { get; set; }
        }
        public class AssignCommitteeRequest
        {
            public int UserId { get; set; }
            public int LevelId { get; set; }
        }
    }
}