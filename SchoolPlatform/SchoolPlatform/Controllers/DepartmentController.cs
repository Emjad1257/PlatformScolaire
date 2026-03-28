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
    public class DepartmentController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public DepartmentController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        [HttpGet("teachers")]
        public async Task<IActionResult> GetTeachersBySchool()
        {
            var schoolIdClaim = User.FindFirst("SchoolId")?.Value;
            var roleClaim = User.FindFirst("RoleInPlatform")?.Value;

            if (roleClaim != "HeadOfDepartment")
                return Forbid();

            if (string.IsNullOrEmpty(schoolIdClaim))
                return Unauthorized("SchoolId not found in token.");

            int schoolId = int.Parse(schoolIdClaim);

            var teachers = await _userManager.Users
                .Where(u => u.RoleInPlatform == "Teacher" && u.SchoolId == schoolId)
                .Select(u => new
                {
                    u.Id,
                    u.FullName,
                    u.Email,
                    u.Subject,
                    u.CanAddStudent,
                    u.CanCreateClass,
                    u.SchoolId
                })
                .ToListAsync();

            return Ok(teachers);
        }

        [HttpPut("grant-add-student/{teacherId}")]
        public async Task<IActionResult> GrantAddStudentPermission(string teacherId)
        {
            var roleClaim = User.FindFirst("RoleInPlatform")?.Value;

            if (roleClaim != "HeadOfDepartment")
                return Forbid();

            var teacher = await _userManager.FindByIdAsync(teacherId);
            if (teacher == null)
                return NotFound("Teacher not found.");

            if (teacher.RoleInPlatform != "Teacher")
                return BadRequest("Selected user is not a teacher.");

            teacher.CanAddStudent = true;

            var result = await _userManager.UpdateAsync(teacher);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new { message = "Add Student permission granted successfully." });
        }

        [HttpPut("remove-add-student/{teacherId}")]
        public async Task<IActionResult> RemoveAddStudentPermission(string teacherId)
        {
            var roleClaim = User.FindFirst("RoleInPlatform")?.Value;

            if (roleClaim != "HeadOfDepartment")
                return Forbid();

            var teacher = await _userManager.FindByIdAsync(teacherId);
            if (teacher == null)
                return NotFound("Teacher not found.");

            if (teacher.RoleInPlatform != "Teacher")
                return BadRequest("Selected user is not a teacher.");

            teacher.CanAddStudent = false;

            var result = await _userManager.UpdateAsync(teacher);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new { message = "Add Student permission removed successfully." });
        }

        [HttpPut("grant-create-class/{teacherId}")]
        public async Task<IActionResult> GrantCreateClassPermission(string teacherId)
        {
            var roleClaim = User.FindFirst("RoleInPlatform")?.Value;

            if (roleClaim != "HeadOfDepartment")
                return Forbid();

            var teacher = await _userManager.FindByIdAsync(teacherId);
            if (teacher == null)
                return NotFound("Teacher not found.");

            if (teacher.RoleInPlatform != "Teacher")
                return BadRequest("Selected user is not a teacher.");

            teacher.CanCreateClass = true;

            var result = await _userManager.UpdateAsync(teacher);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new { message = "Create Class permission granted successfully." });
        }

        [HttpPut("remove-create-class/{teacherId}")]
        public async Task<IActionResult> RemoveCreateClassPermission(string teacherId)
        {
            var roleClaim = User.FindFirst("RoleInPlatform")?.Value;

            if (roleClaim != "HeadOfDepartment")
                return Forbid();

            var teacher = await _userManager.FindByIdAsync(teacherId);
            if (teacher == null)
                return NotFound("Teacher not found.");

            if (teacher.RoleInPlatform != "Teacher")
                return BadRequest("Selected user is not a teacher.");

            teacher.CanCreateClass = false;

            var result = await _userManager.UpdateAsync(teacher);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new { message = "Create Class permission removed successfully." });
        }

        [HttpPost("assign-teacher-to-class")]
        public async Task<IActionResult> AssignTeacherToClass([FromBody] AssignTeacherToClassDto dto)
        {
            var roleClaim = User.FindFirst("RoleInPlatform")?.Value;
            var schoolIdClaim = User.FindFirst("SchoolId")?.Value;

            if (roleClaim != "HeadOfDepartment")
                return Forbid();

            if (string.IsNullOrEmpty(schoolIdClaim))
                return Unauthorized("SchoolId not found in token.");

            int schoolId = int.Parse(schoolIdClaim);

            var teacher = await _userManager.Users
                .FirstOrDefaultAsync(u =>
                    u.Id == dto.TeacherId &&
                    u.RoleInPlatform == "Teacher" &&
                    u.SchoolId == schoolId);

            if (teacher == null)
                return BadRequest("Teacher not found in this school.");

            var classRoom = await _context.ClassRooms
                .FirstOrDefaultAsync(c => c.Id == dto.ClassRoomId && c.SchoolId == schoolId);

            if (classRoom == null)
                return BadRequest("Class not found in this school.");

            var existing = await _context.ClassRoomTeachers
                .FirstOrDefaultAsync(x => x.ClassRoomId == dto.ClassRoomId && x.TeacherId == dto.TeacherId);

            if (existing != null)
                return BadRequest("Teacher already linked to this class.");

            var link = new ClassRoomTeacher
            {
                ClassRoomId = dto.ClassRoomId,
                TeacherId = dto.TeacherId,
                IsPrimary = dto.IsPrimary
            };

            _context.ClassRoomTeachers.Add(link);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Teacher linked to class successfully." });
        }

        [HttpDelete("remove-teacher-from-class/{classRoomId}/{teacherId}")]
        public async Task<IActionResult> RemoveTeacherFromClass(int classRoomId, string teacherId)
        {
            var roleClaim = User.FindFirst("RoleInPlatform")?.Value;

            if (roleClaim != "HeadOfDepartment")
                return Forbid();

            var link = await _context.ClassRoomTeachers
                .FirstOrDefaultAsync(x => x.ClassRoomId == classRoomId && x.TeacherId == teacherId);

            if (link == null)
                return NotFound("Teacher-class link not found.");

            _context.ClassRoomTeachers.Remove(link);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Teacher removed from class successfully." });
        }
    }
}