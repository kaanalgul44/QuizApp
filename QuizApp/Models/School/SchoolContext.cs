using System.Data.Entity;

namespace QuizApp.Models.School
{
    public class SchoolContext : DbContext
    {
        public SchoolContext() : base("name=SchoolContext")
        {
        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<Grade> Grades { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<StudentSubmission> StudentSubmissions { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Configure Decimal precision
            modelBuilder.Entity<Grade>()
                .Property(g => g.GradeValue)
                .HasPrecision(5, 2);

            modelBuilder.Entity<Student>()
                .Property(s => s.AverageGrade)
                .HasPrecision(5, 2);

            modelBuilder.Entity<StudentSubmission>()
                .Property(s => s.Grade)
                .HasPrecision(5, 2);

            base.OnModelCreating(modelBuilder);
        }
    }
}
