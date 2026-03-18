namespace SchoolPlatform.Models
{
    public class School
    {
        public int Id { get; set; }

        public string SchoolName { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public int SubscriptionDurationInMonths { get; set; }

        public DateTime SubscriptionStartDate { get; set; } = DateTime.UtcNow;
        public DateTime SubscriptionEndDate { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
    }
}