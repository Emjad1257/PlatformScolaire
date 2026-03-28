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
    public class StudentObservationsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StudentObservationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateObservation([FromBody] CreateStudentObservationDto dto)
        {
            var role = User.FindFirst("RoleInPlatform")?.Value;
            var teacherId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (role != "Teacher")
                return Forbid();

            if (string.IsNullOrEmpty(teacherId))
                return Unauthorized("Teacher not found in token.");

            var student = await _context.Students
                .Include(s => s.ClassRoom)
                .FirstOrDefaultAsync(s => s.Id == dto.StudentId);

            if (student == null)
                return NotFound("Student not found.");

            if (student.ClassRoom == null || student.ClassRoom.TeacherId != teacherId)
                return Forbid();

            var observation = new StudentObservation
            {
                Behavior = dto.Behavior,
                Motivation = dto.Motivation,
                AcademicPerformance = dto.AcademicPerformance,
                Notes = dto.Notes,
                StudentId = dto.StudentId,
                TeacherId = teacherId
            };

            _context.StudentObservations.Add(observation);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Observation saved successfully." });
        }

        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetStudentObservations(int studentId)
        {
            var teacherId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(teacherId))
                return Unauthorized("Teacher not found in token.");

            var observations = await _context.StudentObservations
                .Where(o => o.StudentId == studentId && o.TeacherId == teacherId)
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new
                {
                    o.Id,
                    o.Behavior,
                    o.Motivation,
                    o.AcademicPerformance,
                    o.Notes,
                    o.CreatedAt
                })
                .ToListAsync();

            return Ok(observations);
        }
    }
}