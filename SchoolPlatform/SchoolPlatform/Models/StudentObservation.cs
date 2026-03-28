namespace SchoolPlatform.Models
{
    public class StudentObservation
    {
        public int Id { get; set; }

        public string Behavior { get; set; } = string.Empty;
        public string Motivation { get; set; } = string.Empty;
        public string AcademicPerformance { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public string TeacherId { get; set; } = string.Empty;
        public ApplicationUser? Teacher { get; set; }
    }
}