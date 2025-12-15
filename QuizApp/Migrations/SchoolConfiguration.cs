using System.Data.Entity.Migrations;
using System.Linq;
using QuizApp.Models.School;

namespace QuizApp.Migrations
{
    public class SchoolConfiguration : DbMigrationsConfiguration<SchoolContext>
    {
        public SchoolConfiguration()
        {
            AutomaticMigrationsEnabled = true;
            AutomaticMigrationDataLossAllowed = true;
            ContextKey = "QuizApp.Models.School.SchoolContext";
        }

        protected override void Seed(SchoolContext context)
        {
            // ==================== ADMIN ====================
            if (!context.Users.Any(u => u.Email == "admin@quizapp.com"))
            {
                context.Users.Add(new User
                {
                    Email = "admin@quizapp.com",
                    Password = "admin",
                    Role = "Admin"
                });
            }

            // ==================== DEPARTMENTS ====================
            var departments = new[]
            {
                "Computer Engineering",
                "Electrical Engineering",
                "Mechanical Engineering",
                "Industrial Engineering",
                "Civil Engineering",
                "Software Engineering"
            };

            foreach (var deptName in departments)
            {
                if (!context.Departments.Any(d => d.DepartmentName == deptName))
                {
                    context.Departments.Add(new Department { DepartmentName = deptName });
                }
            }
            context.SaveChanges();

            // Get department IDs
            var computer = context.Departments.FirstOrDefault(d => d.DepartmentName == "Computer Engineering");
            var electrical = context.Departments.FirstOrDefault(d => d.DepartmentName == "Electrical Engineering");
            var mechanical = context.Departments.FirstOrDefault(d => d.DepartmentName == "Mechanical Engineering");
            var industrial = context.Departments.FirstOrDefault(d => d.DepartmentName == "Industrial Engineering");
            var civil = context.Departments.FirstOrDefault(d => d.DepartmentName == "Civil Engineering");
            var software = context.Departments.FirstOrDefault(d => d.DepartmentName == "Software Engineering");

            // ==================== TEACHERS ====================
            var teacherData = new[]
            {
                new { Name = "John", Surname = "Smith", Email = "john.smith@uni.edu", DeptId = computer?.DepartmentId },
                new { Name = "Emily", Surname = "Johnson", Email = "emily.johnson@uni.edu", DeptId = electrical?.DepartmentId },
                new { Name = "Michael", Surname = "Brown", Email = "michael.brown@uni.edu", DeptId = mechanical?.DepartmentId },
                new { Name = "Sarah", Surname = "Davis", Email = "sarah.davis@uni.edu", DeptId = software?.DepartmentId },
                new { Name = "Robert", Surname = "Wilson", Email = "robert.wilson@uni.edu", DeptId = industrial?.DepartmentId }
            };

            foreach (var t in teacherData)
            {
                if (!context.Users.Any(u => u.Email == t.Email))
                {
                    var user = new User { Email = t.Email, Password = "teacher123", Role = "Teacher" };
                    context.Users.Add(user);
                    context.SaveChanges();

                    context.Teachers.Add(new Teacher
                    {
                        Name = t.Name,
                        Surname = t.Surname,
                        DepartmentId = t.DeptId,
                        UserId = user.UserId,
                        IsApproved = true
                    });
                }
            }
            context.SaveChanges();

            // Get teachers
            var john = context.Teachers.FirstOrDefault(t => t.Name == "John" && t.Surname == "Smith");
            var emily = context.Teachers.FirstOrDefault(t => t.Name == "Emily" && t.Surname == "Johnson");
            var michael = context.Teachers.FirstOrDefault(t => t.Name == "Michael" && t.Surname == "Brown");
            var sarah = context.Teachers.FirstOrDefault(t => t.Name == "Sarah" && t.Surname == "Davis");
            var robert = context.Teachers.FirstOrDefault(t => t.Name == "Robert" && t.Surname == "Wilson");

            // ==================== COURSES ====================
            var courseData = new[]
            {
                new { Name = "Introduction to Programming", DeptId = computer?.DepartmentId, TeacherId = john?.TeacherId },
                new { Name = "Data Structures and Algorithms", DeptId = computer?.DepartmentId, TeacherId = john?.TeacherId },
                new { Name = "Database Management Systems", DeptId = computer?.DepartmentId, TeacherId = john?.TeacherId },
                new { Name = "Circuit Analysis", DeptId = electrical?.DepartmentId, TeacherId = emily?.TeacherId },
                new { Name = "Digital Electronics", DeptId = electrical?.DepartmentId, TeacherId = emily?.TeacherId },
                new { Name = "Thermodynamics", DeptId = mechanical?.DepartmentId, TeacherId = michael?.TeacherId },
                new { Name = "Mechanics of Materials", DeptId = mechanical?.DepartmentId, TeacherId = michael?.TeacherId },
                new { Name = "Software Architecture", DeptId = software?.DepartmentId, TeacherId = sarah?.TeacherId },
                new { Name = "Web Development", DeptId = software?.DepartmentId, TeacherId = sarah?.TeacherId },
                new { Name = "Production Planning", DeptId = industrial?.DepartmentId, TeacherId = robert?.TeacherId },
                new { Name = "Quality Control", DeptId = industrial?.DepartmentId, TeacherId = robert?.TeacherId }
            };

            foreach (var c in courseData)
            {
                if (c.DeptId.HasValue && c.TeacherId.HasValue && !context.Courses.Any(x => x.CourseName == c.Name))
                {
                    context.Courses.Add(new Course
                    {
                        CourseName = c.Name,
                        DepartmentId = c.DeptId.Value,
                        TeacherId = c.TeacherId.Value
                    });
                }
            }
            context.SaveChanges();
        }
    }
}


