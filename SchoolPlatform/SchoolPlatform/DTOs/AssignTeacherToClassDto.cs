namespace SchoolPlatform.DTOs
{
    public class AssignTeacherToClassDto
    {
        public int ClassRoomId { get; set; }
        public string TeacherId { get; set; } = string.Empty;
        public bool IsPrimary { get; set; } = false;
    }
}