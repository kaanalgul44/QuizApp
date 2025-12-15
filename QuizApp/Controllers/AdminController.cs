using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using QuizApp.Models.School;

namespace QuizApp.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private SchoolContext db = new SchoolContext();

        private bool IsAdmin()
        {
            return Session["UserRole"]?.ToString() == "Admin";
        }

        // GET: Admin/Dashboard
        public ActionResult Dashboard()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            ViewBag.StudentCount = db.Students.Count();
            ViewBag.TeacherCount = db.Teachers.Count();
            ViewBag.CourseCount = db.Courses.Count();
            ViewBag.PendingTeachers = db.Teachers.Count(t => !t.IsApproved);
            return View();
        }

        // ==================== STUDENTS ====================
        public ActionResult ManageStudents()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var students = db.Students.Include("Department").Include("User").ToList();
            return View(students);
        }

        public ActionResult CreateStudent()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            ViewBag.Departments = new SelectList(db.Departments, "DepartmentId", "DepartmentName");
            return View();
        }

        [HttpPost]
        public ActionResult CreateStudent(string name, string surname, string email, string password, int departmentId)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            if (db.Users.Any(u => u.Email == email))
            {
                ViewBag.Error = "Email already exists";
                ViewBag.Departments = new SelectList(db.Departments, "DepartmentId", "DepartmentName");
                return View();
            }

            var user = new User { Email = email, Password = password, Role = "Student" };
            db.Users.Add(user);
            db.SaveChanges();

            var student = new Student { Name = name, Surname = surname, DepartmentId = departmentId, UserId = user.UserId };
            db.Students.Add(student);
            db.SaveChanges();

            return RedirectToAction("ManageStudents");
        }

        public ActionResult DeleteStudent(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var student = db.Students.Find(id);
            if (student != null)
            {
                if (student.UserId.HasValue)
                {
                    var user = db.Users.Find(student.UserId.Value);
                    if (user != null) db.Users.Remove(user);
                }
                db.Students.Remove(student);
                db.SaveChanges();
            }
            return RedirectToAction("ManageStudents");
        }

        // ==================== TEACHERS ====================
        public ActionResult ManageTeachers()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var teachers = db.Teachers.Include("Department").Include("User").ToList();
            return View(teachers);
        }

        public ActionResult CreateTeacher()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            ViewBag.Departments = new SelectList(db.Departments, "DepartmentId", "DepartmentName");
            return View();
        }

        [HttpPost]
        public ActionResult CreateTeacher(string name, string surname, string email, string password, int departmentId)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            if (db.Users.Any(u => u.Email == email))
            {
                ViewBag.Error = "Email already exists";
                ViewBag.Departments = new SelectList(db.Departments, "DepartmentId", "DepartmentName");
                return View();
            }

            var user = new User { Email = email, Password = password, Role = "Teacher" };
            db.Users.Add(user);
            db.SaveChanges();

            var teacher = new Teacher { Name = name, Surname = surname, DepartmentId = departmentId, UserId = user.UserId, IsApproved = true };
            db.Teachers.Add(teacher);
            db.SaveChanges();

            return RedirectToAction("ManageTeachers");
        }

        public ActionResult DeleteTeacher(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var teacher = db.Teachers.Find(id);
            if (teacher != null)
            {
                if (teacher.UserId.HasValue)
                {
                    var user = db.Users.Find(teacher.UserId.Value);
                    if (user != null) db.Users.Remove(user);
                }
                db.Teachers.Remove(teacher);
                db.SaveChanges();
            }
            return RedirectToAction("ManageTeachers");
        }

        public ActionResult ApproveTeacher(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var teacher = db.Teachers.Find(id);
            if (teacher != null)
            {
                teacher.IsApproved = true;
                db.SaveChanges();
            }
            return RedirectToAction("ManageTeachers");
        }

        // ==================== ANNOUNCEMENTS ====================
        public ActionResult Announcements()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var announcements = db.Announcements.OrderByDescending(a => a.CreatedDate).ToList();
            return View(announcements);
        }

        public ActionResult CreateAnnouncement()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        public ActionResult CreateAnnouncement(string title, string content)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var userId = (int)Session["UserId"];
            var announcement = new Announcement
            {
                Title = title,
                Content = content,
                CreatedDate = DateTime.Now,
                CreatedByUserId = userId
            };
            db.Announcements.Add(announcement);
            db.SaveChanges();
            return RedirectToAction("Announcements");
        }

        public ActionResult DeleteAnnouncement(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var announcement = db.Announcements.Find(id);
            if (announcement != null)
            {
                db.Announcements.Remove(announcement);
                db.SaveChanges();
            }
            return RedirectToAction("Announcements");
        }

        // ==================== COURSES ====================
        public ActionResult ViewCourses()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var courses = db.Courses.Include("Department").Include("Teacher").ToList();
            return View(courses);
        }

        public ActionResult DeleteCourse(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var course = db.Courses.Find(id);
            if (course != null)
            {
                // Optional: Check/Remove Enrollments, Exams, etc if cascades aren't set
                // For now relying on EF Cascades or simple deletion
                db.Courses.Remove(course);
                db.SaveChanges();
            }
            return RedirectToAction("ViewCourses");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
