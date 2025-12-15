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
    public class StudentController : Controller
    {
        private SchoolContext db = new SchoolContext();

        private bool IsStudent()
        {
            return Session["UserRole"]?.ToString() == "Student";
        }

        private Student GetCurrentStudent()
        {
            var userId = (int?)Session["UserId"];
            if (!userId.HasValue) return null;
            return db.Students.FirstOrDefault(s => s.UserId == userId);
        }

        // GET: Student/Dashboard
        public ActionResult Dashboard()
        {
            if (!IsStudent()) return RedirectToAction("Login", "Account");
            var student = GetCurrentStudent();
            if (student == null) return RedirectToAction("Login", "Account");

            ViewBag.MyCourses = db.Enrollments.Count(e => e.StudentId == student.StudentId);
            ViewBag.PendingExams = db.Exams.Count(e => e.Course.Enrollments.Any(en => en.StudentId == student.StudentId) && (e.Deadline == null || e.Deadline > DateTime.Now));
            return View();
        }

        // ==================== COURSES ====================
        public ActionResult AvailableCourses()
        {
            if (!IsStudent()) return RedirectToAction("Login", "Account");
            var student = GetCurrentStudent();
            var enrolledCourseIds = db.Enrollments.Where(e => e.StudentId == student.StudentId).Select(e => e.CourseId).ToList();
            var availableCourses = db.Courses.Where(c => !enrolledCourseIds.Contains(c.CourseId)).Include("Teacher").Include("Department").ToList();
            return View(availableCourses);
        }

        public ActionResult EnrollCourse(int courseId)
        {
            if (!IsStudent()) return RedirectToAction("Login", "Account");
            var student = GetCurrentStudent();

            if (!db.Enrollments.Any(e => e.StudentId == student.StudentId && e.CourseId == courseId))
            {
                var enrollment = new Enrollment
                {
                    StudentId = student.StudentId,
                    CourseId = courseId,
                    EnrollmentDate = DateTime.Now
                };
                db.Enrollments.Add(enrollment);
                db.SaveChanges();
            }
            return RedirectToAction("MyCourses");
        }

        public ActionResult MyCourses()
        {
            if (!IsStudent()) return RedirectToAction("Login", "Account");
            var student = GetCurrentStudent();
            var courses = db.Enrollments.Where(e => e.StudentId == student.StudentId).Include("Course").Select(e => e.Course).ToList();
            return View(courses);
        }

        // ==================== EXAMS ====================
        public ActionResult MyExams()
        {
            if (!IsStudent()) return RedirectToAction("Login", "Account");
            var student = GetCurrentStudent();
            var enrolledCourseIds = db.Enrollments.Where(e => e.StudentId == student.StudentId).Select(e => e.CourseId).ToList();
            var exams = db.Exams.Where(e => enrolledCourseIds.Contains(e.CourseId)).Include("Course").ToList();
            ViewBag.StudentId = student.StudentId;
            ViewBag.Submissions = db.StudentSubmissions.Where(s => s.StudentId == student.StudentId).ToList();
            return View(exams);
        }

        public ActionResult DownloadExam(int examId)
        {
            var exam = db.Exams.Find(examId);
            if (exam == null || string.IsNullOrEmpty(exam.PdfPath))
            {
                return HttpNotFound();
            }
            var filePath = Server.MapPath("~" + exam.PdfPath);
            if (!System.IO.File.Exists(filePath))
            {
                return HttpNotFound();
            }
            return File(filePath, "application/pdf", Path.GetFileName(filePath));
        }

        public ActionResult UploadAnswer(int examId)
        {
            if (!IsStudent()) return RedirectToAction("Login", "Account");
            ViewBag.ExamId = examId;
            var exam = db.Exams.Find(examId);
            ViewBag.Exam = exam;
            return View();
        }

        [HttpPost]
        public ActionResult UploadAnswer(int examId, HttpPostedFileBase answerFile)
        {
            if (!IsStudent()) return RedirectToAction("Login", "Account");
            var student = GetCurrentStudent();

            var exam = db.Exams.Find(examId);
            if (exam != null && exam.Deadline.HasValue && DateTime.Now > exam.Deadline)
            {
                ViewBag.Error = "Deadline has passed!";
                ViewBag.ExamId = examId;
                ViewBag.Exam = exam;
                return View();
            }

            string pdfPath = null;
            if (answerFile != null && answerFile.ContentLength > 0)
            {
                var uploadsDir = Server.MapPath("~/Uploads/Answers");
                if (!Directory.Exists(uploadsDir)) Directory.CreateDirectory(uploadsDir);
                var fileName = Guid.NewGuid() + "_" + Path.GetFileName(answerFile.FileName);
                var filePath = Path.Combine(uploadsDir, fileName);
                answerFile.SaveAs(filePath);
                pdfPath = "/Uploads/Answers/" + fileName;
            }

            // Check if already submitted
            var existing = db.StudentSubmissions.FirstOrDefault(s => s.StudentId == student.StudentId && s.ExamId == examId);
            if (existing != null)
            {
                existing.AnswerPdfPath = pdfPath;
                existing.SubmittedDate = DateTime.Now;
            }
            else
            {
                var submission = new StudentSubmission
                {
                    StudentId = student.StudentId,
                    ExamId = examId,
                    AnswerPdfPath = pdfPath,
                    SubmittedDate = DateTime.Now,
                    IsGraded = false
                };
                db.StudentSubmissions.Add(submission);
            }
            db.SaveChanges();
            return RedirectToAction("MyExams");
        }

        // ==================== GRADES ====================
        public ActionResult MyGrades()
        {
            if (!IsStudent()) return RedirectToAction("Login", "Account");
            var student = GetCurrentStudent();
            var submissions = db.StudentSubmissions.Where(s => s.StudentId == student.StudentId && s.IsGraded).Include("Exam").Include("Exam.Course").ToList();
            return View(submissions);
        }

        // ==================== ATTENDANCE ====================
        public ActionResult MyAttendance()
        {
            if (!IsStudent()) return RedirectToAction("Login", "Account");
            var student = GetCurrentStudent();
            // Get enrollments directly
            var enrollments = db.Enrollments.Where(e => e.StudentId == student.StudentId).Include("Course").ToList();
            
            return View(enrollments);
        }

        // ==================== ANNOUNCEMENTS ====================
        public ActionResult Announcements()
        {
            if (!IsStudent()) return RedirectToAction("Login", "Account");
            var announcements = db.Announcements.OrderByDescending(a => a.CreatedDate).ToList();
            return View(announcements);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
