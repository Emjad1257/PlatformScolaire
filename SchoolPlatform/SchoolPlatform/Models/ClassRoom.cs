using System.Collections.Generic;

namespace SchoolPlatform.Models
{
    public class ClassRoom
    {
        public int Id { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
        public string SchoolYear { get; set; } = string.Empty;

        public int SchoolId { get; set; }
        public School? School { get; set; }

        public string TeacherId { get; set; } = string.Empty;
        public ApplicationUser? Teacher { get; set; }

        public ICollection<Student> Students { get; set; } = new List<Student>();
        public ICollection<ClassRoomTeacher> ClassRoomTeachers { get; set; } = new List<ClassRoomTeacher>();
    }
}