using ComplaintBoxAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComplaintBoxAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/Auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.EmailOrStudentId) || string.IsNullOrEmpty(request.Password))
                return Ok(new { isSuccess = false, message = "Email/ID aur Password zaroori hain" });

            var user = await _context.Users
                .Where(u =>
                    (u.Email == request.EmailOrStudentId ||
                     u.RegistrationNumber == request.EmailOrStudentId ||
                     u.Username == request.EmailOrStudentId)
                    && u.Password == request.Password
                    && u.IsActive == true)
                .FirstOrDefaultAsync();

            if (user == null)
                return Ok(new { isSuccess = false, message = "Invalid credentials" });

            return Ok(new
            {
                isSuccess = true,
                message = "Login successful",
                userId = user.UserId,
                fullName = $"{user.FirstName} {user.LastName}",
                email = user.Email,
                userType = user.UserType,
                username = user.Username,
                department = user.Department,
                registrationNumber = user.RegistrationNumber,
                isCommitteeMember = user.IsCommitteeMember 		 // ← add karo

            });
        }
    }

    // Request Model - Controller file ke neeche hi rakho
    public class LoginRequest
    {
        public string EmailOrStudentId { get; set; }
        public string Password { get; set; }
    }
}
