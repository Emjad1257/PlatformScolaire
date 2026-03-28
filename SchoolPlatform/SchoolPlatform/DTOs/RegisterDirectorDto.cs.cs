namespace SchoolPlatform.DTOs
{
    public class RegisterDirectorDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public string SchoolName { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public int SubscriptionDurationInMonths { get; set; }
        public DateTime SubscriptionStartDate { get; set; }
    }
}