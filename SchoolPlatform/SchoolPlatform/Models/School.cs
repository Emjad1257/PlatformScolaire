namespace SchoolPlatform.Models
{
    public class School
    {
        public int Id { get; set; }

        public string SchoolName { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public string AcademicEmail { get; set; } = string.Empty;

        public DateTime SchoolYearStartDate { get; set; }
        public DateTime SchoolYearEndDate { get; set; }

        public int SubscriptionDurationInMonths { get; set; }
        public DateTime SubscriptionStartDate { get; set; }
        public DateTime SubscriptionEndDate { get; set; }

        public bool IsActive { get; set; } = true;
        public bool IsAcceptedBySuperAdmin { get; set; } = true;
    }
}