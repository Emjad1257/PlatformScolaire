using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolPlatform.Data;
using SchoolPlatform.DTOs;
using SchoolPlatform.Models;
using System.Security.Claims;

namespace SchoolPlatform.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ClassRoomsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ClassRoomsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateClassRoom([FromBody] CreateClassRoomDto dto)
        {
            var role = User.FindFirst("RoleInPlatform")?.Value;
            var canCreateClass = User.FindFirst("CanCreateClass")?.Value;
            var schoolIdClaim = User.FindFirst("SchoolId")?.Value;
            var teacherId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (role != "Teacher" || canCreateClass != "True")
                return Forbid();

            if (string.IsNullOrEmpty(schoolIdClaim) || string.IsNullOrEmpty(teacherId))
                return Unauthorized("Missing token information.");

            int schoolId = int.Parse(schoolIdClaim);

            var classRoom = new ClassRoom
            {
                ClassName = dto.ClassName,
                Level = dto.Level,
                SchoolYear = dto.SchoolYear,
                SchoolId = schoolId,
                TeacherId = teacherId
            };

            _context.ClassRooms.Add(classRoom);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Class created successfully.",
                classRoom = new
                {
                    classRoom.Id,
                    classRoom.ClassName,
                    classRoom.Level,
                    classRoom.SchoolYear,
                    classRoom.SchoolId,
                    classRoom.TeacherId
                }
            });
        }

        [HttpGet("my-classes")]
        public async Task<IActionResult> GetMyClasses()
        {
            var teacherId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(teacherId))
                return Unauthorized("Teacher not found in token.");

            var classes = await _context.ClassRooms
                .Include(c => c.ClassRoomTeachers)
                .Where(c =>
                    c.TeacherId == teacherId ||
                    c.ClassRoomTeachers.Any(x => x.TeacherId == teacherId))
                .Select(c => new
                {
                    c.Id,
                    c.ClassName,
                    c.Level,
                    c.SchoolYear,
                    StudentCount = _context.Students.Count(s => s.ClassRoomId == c.Id)
                })
                .ToListAsync();

            return Ok(classes);
        }

        [HttpGet("school-classes")]
        public async Task<IActionResult> GetSchoolClasses()
        {
            var schoolIdClaim = User.FindFirst("SchoolId")?.Value;
            var role = User.FindFirst("RoleInPlatform")?.Value;

            if (role != "HeadOfDepartment" && role != "Director")
                return Forbid();

            if (string.IsNullOrEmpty(schoolIdClaim))
                return Unauthorized("SchoolId not found in token.");

            int schoolId = int.Parse(schoolIdClaim);

            var classes = await _context.ClassRooms
                .Where(c => c.SchoolId == schoolId)
                .Select(c => new
                {
                    c.Id,
                    c.ClassName,
                    c.Level,
                    c.SchoolYear,
                    c.SchoolId,
                    c.TeacherId
                })
                .ToListAsync();

            return Ok(classes);
        }
    }
}