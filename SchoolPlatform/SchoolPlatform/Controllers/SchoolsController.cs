using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolPlatform.Data;
using SchoolPlatform.Models;

namespace SchoolPlatform.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SchoolsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SchoolsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetSchools()
        {
            var schools = await _context.Schools.ToListAsync();
            return Ok(schools);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSchool(School school)
        {
            school.SubscriptionEndDate = school.SubscriptionStartDate.AddMonths(school.SubscriptionDurationInMonths);

            _context.Schools.Add(school);
            await _context.SaveChangesAsync();

            return Ok(school);
        }
    }
}