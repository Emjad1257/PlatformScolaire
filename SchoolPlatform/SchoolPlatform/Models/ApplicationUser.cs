using Microsoft.AspNetCore.Identity;

namespace SchoolPlatform.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;

        public string RoleInPlatform { get; set; } = "Teacher";

        public bool IsApproved { get; set; } = false;

        public int? SchoolId { get; set; }
        public School? School { get; set; }
    }
}