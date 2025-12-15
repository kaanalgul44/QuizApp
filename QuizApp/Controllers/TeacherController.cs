using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QuizApp.Models.School;

namespace QuizApp.Controllers
{
    [Authorize]
    public class TeacherController : Controller
    {
        private SchoolContext db = new SchoolContext();

        private bool IsTeacher()
        {
            return Session["UserRole"]?.ToString() == "Teacher";
        }

        private Teacher GetCurrentTeacher()
        {
            var userId = (int?)Session["UserId"];
            if (!userId.HasValue) return null;
            return db.Teachers.FirstOrDefault(t => t.UserId == userId);
        }

        // GET: Teacher/Dashboard
        public ActionResult Dashboard()
        {
            if (!IsTeacher()) return RedirectToAction("Login", "Account");
            var teacher = GetCurrentTeacher();
            if (teacher == null) return RedirectToAction("Login", "Account");

            ViewBag.MyCourses = db.Courses.Where(c => c.TeacherId == teacher.TeacherId).Count();
            ViewBag.TotalStudents = db.Enrollments.Where(e => e.Course.TeacherId == teacher.TeacherId).Select(e => e.StudentId).Distinct().Count();
            return View();
        }

        // ==================== COURSES ====================
        public ActionResult MyCourses()
        {
            if (!IsTeacher()) return RedirectToAction("Login", "Account");
            var teacher = GetCurrentTeacher();
            var courses = db.Courses.Where(c => c.TeacherId == teacher.TeacherId).Include("Department").ToList();
            return View(courses);
        }

        public ActionResult CreateCourse()
        {
            if (!IsTeacher()) return RedirectToAction("Login", "Account");
            ViewBag.Departments = new SelectList(db.Departments, "DepartmentId", "DepartmentName");
            return View();
        }

        [HttpPost]
        public ActionResult CreateCourse(string courseName, int departmentId)
        {
            if (!IsTeacher()) return RedirectToAction("Login", "Account");
            var teacher = GetCurrentTeacher();

            var course = new Course
            {
                CourseName = courseName,
                DepartmentId = departmentId,
                TeacherId = teacher.TeacherId
            };
            db.Courses.Add(course);
            db.SaveChanges();
            return RedirectToAction("MyCourses");
        }

        // ==================== EXAMS ====================
        public ActionResult MyExams()
        {
            if (!IsTeacher()) return RedirectToAction("Login", "Account");
            var teacher = GetCurrentTeacher();
            var exams = db.Exams.Where(e => e.Course.TeacherId == teacher.TeacherId).Include("Course").ToList();
            return View(exams);
        }

        public ActionResult CreateExam()
        {
            if (!IsTeacher()) return RedirectToAction("Login", "Account");
            var teacher = GetCurrentTeacher();
            ViewBag.Courses = new SelectList(db.Courses.Where(c => c.TeacherId == teacher.TeacherId), "CourseId", "CourseName");
            return View();
        }

        [HttpPost]
        public ActionResult CreateExam(string examTitle, int courseId, DateTime examDate, DateTime? deadline, HttpPostedFileBase pdfFile)
        {
            if (!IsTeacher()) return RedirectToAction("Login", "Account");

            string pdfPath = null;
            if (pdfFile != null && pdfFile.ContentLength > 0)
            {
                var uploadsDir = Server.MapPath("~/Uploads/Exams");
                if (!Directory.Exists(uploadsDir)) Directory.CreateDirectory(uploadsDir);
                var fileName = Guid.NewGuid() + "_" + Path.GetFileName(pdfFile.FileName);
                var filePath = Path.Combine(uploadsDir, fileName);
                pdfFile.SaveAs(filePath);
                pdfPath = "/Uploads/Exams/" + fileName;
            }

            var exam = new Exam
            {
                ExamTitle = examTitle,
                CourseId = courseId,
                ExamDate = examDate,
                Deadline = deadline,
                PdfPath = pdfPath
            };
            db.Exams.Add(exam);
            db.SaveChanges();
            return RedirectToAction("MyExams");
        }

        // ==================== GRADING ====================
        public ActionResult Submissions(int examId)
        {
            if (!IsTeacher()) return RedirectToAction("Login", "Account");
            var submissions = db.StudentSubmissions.Where(s => s.ExamId == examId).Include("Student").Include("Exam").ToList();
            ViewBag.ExamId = examId;
            return View(submissions);
        }

        [HttpPost]
        public ActionResult GradeSubmission(int submissionId, decimal grade)
        {
            if (!IsTeacher()) return RedirectToAction("Login", "Account");
            var submission = db.StudentSubmissions.Find(submissionId);
            if (submission != null)
            {
                submission.Grade = grade;
                submission.IsGraded = true;
                db.SaveChanges();
            }
            return RedirectToAction("Submissions", new { examId = submission?.ExamId });
        }

        // ==================== ATTENDANCE ====================
        public ActionResult Attendance(int courseId)
        {
            if (!IsTeacher()) return RedirectToAction("Login", "Account");
            // Load enrollments with student data
            var enrollments = db.Enrollments.Where(e => e.CourseId == courseId).Include("Student").ToList();
            
            var course = db.Courses.Find(courseId);
            ViewBag.Course = course;
            
            // Pass enrollments directly to view to access Student and Attendance data
            return View(enrollments);
        }

        [HttpPost]
        public ActionResult TakeAttendance(int courseId, int[] studentIds, int[] attendedCounts, int[] totalCounts)
        {
            if (!IsTeacher()) return RedirectToAction("Login", "Account");

            if (studentIds != null && attendedCounts != null && totalCounts != null)
            {
                for (int i = 0; i < studentIds.Length; i++)
                {
                    var sId = studentIds[i];
                    var enrollment = db.Enrollments.FirstOrDefault(e => e.CourseId == courseId && e.StudentId == sId);
                    if (enrollment != null)
                    {
                        enrollment.AttendedClasses = attendedCounts[i];
                        enrollment.TotalClasses = totalCounts[i];
                    }
                }
                db.SaveChanges();
            }
            return RedirectToAction("MyCourses");
        }

        // ==================== ENROLLED STUDENTS ====================
        public ActionResult EnrolledStudents(int courseId)
        {
            if (!IsTeacher()) return RedirectToAction("Login", "Account");
            var students = db.Enrollments.Where(e => e.CourseId == courseId).Include("Student").Select(e => e.Student).ToList();
            ViewBag.Course = db.Courses.Find(courseId);
            return View(students);
        }

        // ==================== ANNOUNCEMENTS ====================
        public ActionResult Announcements()
        {
            if (!IsTeacher()) return RedirectToAction("Login", "Account");
            var announcements = db.Announcements.OrderByDescending(a => a.CreatedDate).ToList();
            return View(announcements);
        }

        public ActionResult CreateAnnouncement()
        {
            if (!IsTeacher()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        public ActionResult CreateAnnouncement(string title, string content)
        {
            if (!IsTeacher()) return RedirectToAction("Login", "Account");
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

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
