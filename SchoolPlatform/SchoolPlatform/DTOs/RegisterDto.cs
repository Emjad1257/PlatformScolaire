namespace SchoolPlatform.DTOs
{
    public class RegisterDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public int? SchoolId { get; set; }

        public string RoleInPlatform { get; set; } = "Teacher";
    }
}