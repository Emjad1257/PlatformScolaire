namespace SchoolPlatform.Models
{
    public class ClassRoomTeacher
    {
        public int Id { get; set; }

        public int ClassRoomId { get; set; }
        public ClassRoom? ClassRoom { get; set; }

        public string TeacherId { get; set; } = string.Empty;
        public ApplicationUser? Teacher { get; set; }

        public bool IsPrimary { get; set; } = false;
    }
}