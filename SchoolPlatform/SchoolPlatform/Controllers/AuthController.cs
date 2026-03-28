using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SchoolPlatform.Data;
using SchoolPlatform.DTOs;
using SchoolPlatform.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SchoolPlatform.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(dto.Email);
                if (user == null)
                    return Unauthorized("Invalid email or password.");

                var validPassword = await _userManager.CheckPasswordAsync(user, dto.Password);
                if (!validPassword)
                    return Unauthorized("Invalid email or password.");

                if (!user.IsApproved)
                    return Unauthorized("Your account is not approved yet.");

                School? school = null;

                if (user.SchoolId.HasValue)
                {
                    school = await _context.Schools.FindAsync(user.SchoolId.Value);
                    if (school == null)
                        return Unauthorized("School not found.");

                    if (!school.IsActive)
                        return Unauthorized("School is inactive.");

                    if (!school.IsAcceptedBySuperAdmin)
                        return Unauthorized("School is not accepted yet.");

                    if (school.SubscriptionEndDate.Date <= DateTime.UtcNow.Date)
                        return Unauthorized("School subscription has expired.");
                }

                if (user.RoleInPlatform == "Candidature")
                    return Unauthorized("Your candidature account has no access yet.");

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id),
                    new Claim(ClaimTypes.Name, user.FullName),
                    new Claim(ClaimTypes.Email, user.Email ?? ""),
                    new Claim("RoleInPlatform", user.RoleInPlatform),
                    new Claim("SchoolId", user.SchoolId?.ToString() ?? ""),
                    new Claim("CanAddStudent", user.CanAddStudent.ToString()),
                    new Claim("CanCreateClass", user.CanCreateClass.ToString()),
                    new Claim("MustChangePassword", user.MustChangePassword.ToString()),
                    new Claim("IsFirstLogin", user.IsFirstLogin.ToString())
                };

                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: _configuration["Jwt:Issuer"],
                    audience: _configuration["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddHours(3),
                    signingCredentials: creds
                );

                return Ok(new
                {
                    token = new JwtSecurityTokenHandler().WriteToken(token),
                    fullName = user.FullName,
                    role = user.RoleInPlatform,
                    schoolId = user.SchoolId,
                    canAddStudent = user.CanAddStudent,
                    canCreateClass = user.CanCreateClass,
                    mustChangePassword = user.MustChangePassword,
                    isFirstLogin = user.IsFirstLogin,
                    schoolAccepted = school?.IsAcceptedBySuperAdmin ?? false,
                    subscriptionEndDate = school?.SubscriptionEndDate,
                    academicEmail = school?.AcademicEmail
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Login error: {ex.Message}");
            }
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not found.");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound("User not found.");

            var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            user.MustChangePassword = false;
            user.IsFirstLogin = false;

            await _userManager.UpdateAsync(user);

            return Ok(new { message = "Password changed successfully." });
        }

        [HttpPut("update-profile")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile(UpdateProfileDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not found.");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound("User not found.");

            user.FullName = dto.FullName;
            user.Phone = dto.Phone;
            user.Address = dto.Address;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new { message = "Profile updated successfully." });
        }
    }
}