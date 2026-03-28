using Microsoft.AspNetCore.Identity;

namespace SchoolPlatform.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string RoleInPlatform { get; set; } = string.Empty;
        public bool IsApproved { get; set; } = true;

        public string? Phone { get; set; }
        public string? Subject { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Address { get; set; }

        public bool CanAddStudent { get; set; } = false;
        public bool CanCreateClass { get; set; } = false;

        public bool MustChangePassword { get; set; } = false;
        public bool IsFirstLogin { get; set; } = true;

        public string? AcademicEmail { get; set; }

        public int? SchoolId { get; set; }
        public School? School { get; set; }
    }
}