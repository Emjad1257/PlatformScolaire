using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolPlatform.Data;
using SchoolPlatform.DTOs;
using SchoolPlatform.Models;

namespace SchoolPlatform.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SuperAdminController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public SuperAdminController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        [HttpPost("register-director-school")]
        public async Task<IActionResult> RegisterDirectorAndSchool(RegisterDirectorBySuperAdminDto dto)
        {
            var roleClaim = User.FindFirst("RoleInPlatform")?.Value;

            if (roleClaim != "SuperAdmin")
                return Forbid();

            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
                return BadRequest("Email already exists.");

            var school = new School
            {
                SchoolName = dto.SchoolName,
                Country = dto.Country,
                Address = dto.Address,
                AcademicEmail = dto.AcademicEmail,
                SchoolYearStartDate = dto.SchoolYearStartDate,
                SchoolYearEndDate = dto.SchoolYearEndDate,
                SubscriptionDurationInMonths = dto.SubscriptionDurationInMonths,
                SubscriptionStartDate = dto.SubscriptionStartDate,
                SubscriptionEndDate = dto.SubscriptionStartDate.AddMonths(dto.SubscriptionDurationInMonths),
                IsActive = true,
                IsAcceptedBySuperAdmin = true
            };

            _context.Schools.Add(school);
            await _context.SaveChangesAsync();

            var director = new ApplicationUser
            {
                FullName = dto.FullName,
                UserName = dto.Email,
                Email = dto.Email,
                AcademicEmail = dto.AcademicEmail,
                SchoolId = school.Id,
                RoleInPlatform = "Director",
                IsApproved = true,
                MustChangePassword = true,
                IsFirstLogin = true
            };

            var result = await _userManager.CreateAsync(director, dto.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new
            {
                message = "Director and school created successfully."
            });
        }

        [HttpGet("schools")]
        public async Task<IActionResult> GetAllSchools()
        {
            var roleClaim = User.FindFirst("RoleInPlatform")?.Value;

            if (roleClaim != "SuperAdmin")
                return Forbid();

            var schools = await _context.Schools
                .Select(s => new
                {
                    s.Id,
                    s.SchoolName,
                    s.Country,
                    s.Address,
                    s.AcademicEmail,
                    s.SchoolYearStartDate,
                    s.SchoolYearEndDate,
                    s.SubscriptionDurationInMonths,
                    s.SubscriptionStartDate,
                    s.SubscriptionEndDate,
                    s.IsActive,
                    s.IsAcceptedBySuperAdmin
                })
                .ToListAsync();

            return Ok(schools);
        }

        [HttpPut("block-school/{schoolId}")]
        public async Task<IActionResult> BlockSchool(int schoolId)
        {
            var roleClaim = User.FindFirst("RoleInPlatform")?.Value;

            if (roleClaim != "SuperAdmin")
                return Forbid();

            var school = await _context.Schools.FindAsync(schoolId);
            if (school == null)
                return NotFound("School not found.");

            school.IsActive = false;
            await _context.SaveChangesAsync();

            return Ok(new { message = "School access blocked successfully." });
        }

        [HttpPut("unblock-school/{schoolId}")]
        public async Task<IActionResult> UnblockSchool(int schoolId)
        {
            var roleClaim = User.FindFirst("RoleInPlatform")?.Value;

            if (roleClaim != "SuperAdmin")
                return Forbid();

            var school = await _context.Schools.FindAsync(schoolId);
            if (school == null)
                return NotFound("School not found.");

            school.IsActive = true;
            await _context.SaveChangesAsync();

            return Ok(new { message = "School access unblocked successfully." });
        }

        [HttpPut("accept-school/{schoolId}")]
        public async Task<IActionResult> AcceptSchool(int schoolId)
        {
            var roleClaim = User.FindFirst("RoleInPlatform")?.Value;

            if (roleClaim != "SuperAdmin")
                return Forbid();

            var school = await _context.Schools.FindAsync(schoolId);
            if (school == null)
                return NotFound("School not found.");

            school.IsAcceptedBySuperAdmin = true;
            await _context.SaveChangesAsync();

            return Ok(new { message = "School accepted successfully." });
        }

        [HttpPut("reject-school/{schoolId}")]
        public async Task<IActionResult> RejectSchool(int schoolId)
        {
            var roleClaim = User.FindFirst("RoleInPlatform")?.Value;

            if (roleClaim != "SuperAdmin")
                return Forbid();

            var school = await _context.Schools.FindAsync(schoolId);
            if (school == null)
                return NotFound("School not found.");

            school.IsAcceptedBySuperAdmin = false;
            await _context.SaveChangesAsync();

            return Ok(new { message = "School rejected successfully." });
        }
    }
}