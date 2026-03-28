namespace SchoolPlatform.DTOs
{
    public class CreateStudentDto
    {
        public string StudentCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Address { get; set; }
        public int ClassRoomId { get; set; }
    }
}