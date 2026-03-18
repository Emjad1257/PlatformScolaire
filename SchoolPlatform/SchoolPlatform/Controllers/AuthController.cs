using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SchoolPlatform.Data;
using SchoolPlatform.DTOs;
using SchoolPlatform.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using SchoolPlatform.Data;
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

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
                return BadRequest("Email already exists.");

            if (dto.SchoolId.HasValue)
            {
                var school = await _context.Schools.FindAsync(dto.SchoolId.Value);
                if (school == null)
                    return BadRequest("School not found.");
            }

            var user = new ApplicationUser
            {
                FullName = dto.FullName,
                UserName = dto.Email,
                Email = dto.Email,
                SchoolId = dto.SchoolId,
                RoleInPlatform = dto.RoleInPlatform,
                IsApproved = true
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new
            {
                message = "Account created successfully. Waiting for admin approval."
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                return Unauthorized("Invalid email or password.");

            var validPassword = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!validPassword)
                return Unauthorized("Invalid email or password.");

            if (!user.IsApproved)
                return Unauthorized("Your account is not approved yet.");

            if (user.SchoolId.HasValue)
            {
                var school = await _context.Schools.FindAsync(user.SchoolId.Value);
                if (school == null)
                    return Unauthorized("School not found.");

                if (!school.IsActive)
                    return Unauthorized("School is inactive.");

                if (school.SubscriptionEndDate < DateTime.UtcNow)
                    return Unauthorized("School subscription has expired.");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email ?? ""),
                new Claim("RoleInPlatform", user.RoleInPlatform),
                new Claim("SchoolId", user.SchoolId?.ToString() ?? "")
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
                schoolId = user.SchoolId
            });
        }
    }
}