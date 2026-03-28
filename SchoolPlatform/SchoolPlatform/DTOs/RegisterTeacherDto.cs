namespace SchoolPlatform.DTOs
{
    public class RegisterTeacherDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public string? Phone { get; set; }
        public string? Subject { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Address { get; set; }

        public int SchoolId { get; set; }

        public string RoleInPlatform { get; set; } = "Teacher";
    }
}