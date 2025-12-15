using System.Linq;
using System.Web.Mvc;
using QuizApp.Models.School;
using System.Web.Security;

namespace QuizApp.Controllers
{
    public class AccountController : Controller
    {
        private SchoolContext db = new SchoolContext();

        // GET: Account/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            var user = db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user != null)
            {
                // Check for Teacher approval
                if (user.Role == "Teacher")
                {
                    var teacher = db.Teachers.FirstOrDefault(t => t.UserId == user.UserId);
                    if (teacher != null && !teacher.IsApproved)
                    {
                        ViewBag.Error = "Your account is pending Admin approval.";
                        return View();
                    }
                }

                FormsAuthentication.SetAuthCookie(user.Email, false);
                Session["UserRole"] = user.Role;
                Session["UserId"] = user.UserId;

                if (user.Role == "Admin") return RedirectToAction("Dashboard", "Admin");
                if (user.Role == "Teacher") return RedirectToAction("Dashboard", "Teacher");
                if (user.Role == "Student") return RedirectToAction("Dashboard", "Student");

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Invalid email or password";
            return View();
        }

        // GET: Account/Register
        public ActionResult Register()
        {
            ViewBag.Departments = new SelectList(db.Departments, "DepartmentId", "DepartmentName");
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        public ActionResult Register(string name, string surname, string email, string password, int departmentId, string role)
        {
            if (ModelState.IsValid)
            {
                if (db.Users.Any(u => u.Email == email))
                {
                    ViewBag.Error = "Email already registered";
                    ViewBag.Departments = new SelectList(db.Departments, "DepartmentId", "DepartmentName");
                    return View();
                }

                // Force valid role
                if (role != "Student" && role != "Teacher") role = "Student";

                var newUser = new User
                {
                    Email = email,
                    Password = password,
                    Role = role
                };
                db.Users.Add(newUser);
                db.SaveChanges();

                if (role == "Student")
                {
                    var newStudent = new Student
                    {
                        Name = name,
                        Surname = surname,
                        DepartmentId = departmentId,
                        UserId = newUser.UserId
                    };
                    db.Students.Add(newStudent);
                }
                else if (role == "Teacher")
                {
                    var newTeacher = new Teacher
                    {
                        Name = name,
                        Surname = surname,
                        DepartmentId = departmentId,
                        UserId = newUser.UserId,
                        IsApproved = false // Pending approval
                    };
                    db.Teachers.Add(newTeacher);
                }

                db.SaveChanges();

                if (role == "Teacher")
                {
                     ViewBag.Error = "Registration successful! Please wait for Admin approval to login.";
                     return View("Login"); 
                }

                return RedirectToAction("Login");
            }
            return View();
        }

        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            return RedirectToAction("Login");
        }

        [Authorize]
        public ActionResult AdminDashboard()
        {
            if (Session["UserRole"]?.ToString() != "Admin") return RedirectToAction("Login");
            return View();
        }

        [Authorize]
        public ActionResult TeacherDashboard()
        {
            if (Session["UserRole"]?.ToString() != "Teacher") return RedirectToAction("Login");
            return View();
        }

        [Authorize]
        public ActionResult StudentDashboard()
        {
            if (Session["UserRole"]?.ToString() != "Student") return RedirectToAction("Login");
            return View();
        }

        // Admin: Create Teacher
        [Authorize]
        public ActionResult CreateTeacher()
        {
            if (Session["UserRole"]?.ToString() != "Admin") return RedirectToAction("Login");
            ViewBag.Departments = new SelectList(db.Departments, "DepartmentId", "DepartmentName");
            return View();
        }

        [HttpPost]
        [Authorize]
        public ActionResult CreateTeacher(string name, string surname, string email, string password, int departmentId)
        {
            if (Session["UserRole"]?.ToString() != "Admin") return RedirectToAction("Login");

            if (db.Users.Any(u => u.Email == email))
            {
                ViewBag.Error = "Email already registered";
                ViewBag.Departments = new SelectList(db.Departments, "DepartmentId", "DepartmentName");
                return View();
            }

            var newUser = new User { Email = email, Password = password, Role = "Teacher" };
            db.Users.Add(newUser);
            db.SaveChanges();

            var newTeacher = new Teacher { Name = name, Surname = surname, DepartmentId = departmentId, UserId = newUser.UserId };
            db.Teachers.Add(newTeacher);
            db.SaveChanges();

            return RedirectToAction("AdminDashboard");
        }
    }
}
