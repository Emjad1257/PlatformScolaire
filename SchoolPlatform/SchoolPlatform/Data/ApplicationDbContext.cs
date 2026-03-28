using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SchoolPlatform.Models;

namespace SchoolPlatform.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public required DbSet<School> Schools { get; set; }
        public required DbSet<ClassRoom> ClassRooms { get; set; }
        public required DbSet<Student> Students { get; set; }
        public required DbSet<StudentObservation> StudentObservations { get; set; }
        public required DbSet<ClassRoomTeacher> ClassRoomTeachers { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ClassRoom>()
                .HasOne(c => c.School)
                .WithMany()
                .HasForeignKey(c => c.SchoolId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ClassRoom>()
                .HasOne(c => c.Teacher)
                .WithMany()
                .HasForeignKey(c => c.TeacherId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Student>()
                .HasOne(s => s.ClassRoom)
                .WithMany(c => c.Students)
                .HasForeignKey(s => s.ClassRoomId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Student>()
                .HasOne(s => s.School)
                .WithMany()
                .HasForeignKey(s => s.SchoolId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<StudentObservation>()
                .HasOne(o => o.Student)
                .WithMany(s => s.Observations)
                .HasForeignKey(o => o.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<StudentObservation>()
                .HasOne(o => o.Teacher)
                .WithMany()
                .HasForeignKey(o => o.TeacherId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ClassRoomTeacher>()
                .HasOne(ct => ct.ClassRoom)
                .WithMany(c => c.ClassRoomTeachers)
                .HasForeignKey(ct => ct.ClassRoomId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ClassRoomTeacher>()
                .HasOne(ct => ct.Teacher)
                .WithMany()
                .HasForeignKey(ct => ct.TeacherId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}