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
    public class StudentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("class/{classRoomId}")]
        public async Task<IActionResult> GetStudentsByClass(int classRoomId)
        {
            var teacherId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(teacherId))
                return Unauthorized("Teacher not found in token.");

            var classRoom = await _context.ClassRooms
                .Include(c => c.ClassRoomTeachers)
                .FirstOrDefaultAsync(c =>
                    c.Id == classRoomId &&
                    (
                        c.TeacherId == teacherId ||
                        c.ClassRoomTeachers.Any(x => x.TeacherId == teacherId)
                    ));

            if (classRoom == null)
                return BadRequest("Class not found or not assigned to this teacher.");

            var students = await _context.Students
                .Where(s => s.ClassRoomId == classRoomId)
                .Select(s => new
                {
                    s.Id,
                    s.StudentCode,
                    s.FullName,
                    s.Gender,
                    s.Address,
                    s.DateOfBirth
                })
                .ToListAsync();

            return Ok(students);
        }

        [HttpPost]
        public async Task<IActionResult> CreateStudent([FromBody] CreateStudentDto dto)
        {
            try
            {
                var role = User.FindFirst("RoleInPlatform")?.Value;
                var canAddStudent = User.FindFirst("CanAddStudent")?.Value;
                var teacherId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (role != "Teacher" || canAddStudent != "True")
                    return Forbid();

                if (string.IsNullOrEmpty(teacherId))
                    return Unauthorized("Teacher not found in token.");

                if (dto == null || dto.ClassRoomId <= 0)
                    return BadRequest("ClassRoomId is required.");

                var classRoom = await _context.ClassRooms
                    .Include(c => c.ClassRoomTeachers)
                    .FirstOrDefaultAsync(c =>
                        c.Id == dto.ClassRoomId &&
                        (
                            c.TeacherId == teacherId ||
                            c.ClassRoomTeachers.Any(x => x.TeacherId == teacherId)
                        ));

                if (classRoom == null)
                    return BadRequest("Class not found or not assigned to this teacher.");

                var student = new Student
                {
                    StudentCode = dto.StudentCode,
                    FullName = dto.FullName,
                    DateOfBirth = dto.DateOfBirth,
                    Gender = dto.Gender,
                    Address = dto.Address,
                    ClassRoomId = dto.ClassRoomId,
                    SchoolId = classRoom.SchoolId
                };

                _context.Students.Add(student);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Student created successfully.",
                    student = new
                    {
                        student.Id,
                        student.StudentCode,
                        student.FullName,
                        student.DateOfBirth,
                        student.Gender,
                        student.Address,
                        student.ClassRoomId,
                        student.SchoolId
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("my-students")]
        public async Task<IActionResult> GetMyStudents()
        {
            var teacherId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(teacherId))
                return Unauthorized("Teacher not found in token.");

            var students = await _context.Students
                .Include(s => s.ClassRoom)
                    .ThenInclude(c => c.ClassRoomTeachers)
                .Where(s =>
                    s.ClassRoom != null &&
                    (
                        s.ClassRoom.TeacherId == teacherId ||
                        s.ClassRoom.ClassRoomTeachers.Any(x => x.TeacherId == teacherId)
                    ))
                .Select(s => new
                {
                    s.Id,
                    s.StudentCode,
                    s.FullName,
                    s.Gender,
                    s.Address,
                    ClassName = s.ClassRoom!.ClassName,
                    Level = s.ClassRoom.Level,
                    SchoolYear = s.ClassRoom.SchoolYear
                })
                .ToListAsync();

            return Ok(students);
        }
    }
}