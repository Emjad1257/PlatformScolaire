namespace SchoolPlatform.DTOs
{
    public class CreateStudentObservationDto
    {
        public string Behavior { get; set; } = string.Empty;
        public string Motivation { get; set; } = string.Empty;
        public string AcademicPerformance { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public int StudentId { get; set; }
    }
}