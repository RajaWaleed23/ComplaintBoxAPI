using ComplaintBoxAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComplaintBoxAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Categories
        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _context.ComplaintLevels
                .Where(c => c.IsActive == true)
                .Select(c => new
                {
                    levelId = c.LevelId,
                    levelName = c.LevelName,
                    description = c.Description
                })
                .ToListAsync();
            return Ok(categories);
        }

        // GET: api/Categories/{levelId}/sub-levels
        [HttpGet("{levelId}/sub-levels")]
        public async Task<IActionResult> GetSubLevels(int levelId)
        {
            var subLevels = await _context.ComplaintSubLevels
                .Where(s => s.LevelId == levelId && s.IsActive == true)
                .Select(s => new
                {
                    subLevelId = s.SubLevelId,
                    subLevelName = s.SubLevelName,
                    description = s.Description,
                    priority = s.Priority  

                })
                .ToListAsync();

            return Ok(new { isSuccess = true, subLevels });
        }

    }
}