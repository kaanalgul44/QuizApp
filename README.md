# School Management System 🎓

A comprehensive, role-based School Management System built with ASP.NET MVC 5 and Entity Framework. This web application streamlines the interaction between Administrators, Teachers, and Students, handling course management, exams, grading, attendance, and announcements.

## 🚀 Features

### 👨‍💼 Admin Module
*   **Dashboard**: Overview of system statistics (Total Students, Teachers, Courses).
*   **Teacher Management**: Register, Approve, and Delete teachers.
*   **Student Management**: Manage student accounts and enrollments.
*   **Course Management**: View all courses and system-wide modifications.
*   **Announcements**: Post system-wide announcements visible to all users.

### 👨‍🏫 Teacher Module
*   **Course Management**: Create and manage own courses.
*   **Exam System**: Create exams with PDF uploads and strict deadlines.
*   **Grading**: View student submissions, download answer PDFs, and assign grades.
*   **Attendance**: Track student attendance with a summary system (Attended/Total classes).
*   **Announcements**: Post course-specific updates.

### 👨‍🎓 Student Module
*   **Course Enrollment**: Browse available courses and self-enroll.
*   **My Courses**: Access enrolled courses and materials.
*   **Exams**: Download exam papers and upload answer PDFs before deadlines.
*   **Gradebook**: View grades and feedback for all submissions.
*   **Attendance Tracking**: Monitor personal attendance status (Pass/Fail based on 80% threshold).

## 🛠️ Tech Stack
*   **Framework**: ASP.NET MVC 5 (.NET Framework)
*   **Language**: C#
*   **Database**: SQL Server (LocalDB) via Entity Framework Code First
*   **Frontend**: HTML5, CSS3, Razor View Engine
*   **Authentication**: ASP.NET Identity / Custom Role-based Auth

## ⚙️ Installation & Setup

1.  **Clone the Repository**
    ```bash
    git clone https://github.com/kaanalgul44/QuizApp.git
    ```
2.  **Open in Visual Studio**
    *   Open `QuizApp.sln` in Visual Studio 2019 or later.
3.  **Database Configuration**
    *   The project uses `LocalDB` by default. Ensure your `Web.config` connection string is correct for your environment.
    *   **First Run**: When you run the application, Entity Framework will automatically create the database and seed initial data.
    *   *Note: If you are updating from an older version, you may need to drop the existing database to allow the new English seed data to populate correctly.*
4.  **Run the Application**
    *   Press `F5` or click "Start Debugging".
    *   **Important**: The application uses `SchoolConfiguration` to seed the database.
    *   If you encounter database errors, try changing the `SchoolContext` connection string in `Web.config` to match your local SQL instance (e.g., `.\SQLEXPRESS`).

## ⚠️ Important Note on Data
Since the database is created locally:
*   **Fresh Start**: When you run this project on a new machine, it will start with a fresh database populated only with the default **Admin**, **Departments**, and **Sample Teachers**.
*   **Data Persistence**: Any students or exams created during your testing will remain in your local database `(LocalDb)\MSSQLLocalDB` until you explicitly delete the database.

## 🔐 Default Login Credentials

The system comes pre-loaded with the following accounts for testing:

| Role | Email | Password |
|------|-------|----------|
| **Admin** | `admin@quizapp.com` | `admin` |
| **Teacher** | `john.smith@uni.edu` | `teacher123` |

*> **Note**: New Teacher registrations require Admin approval before they can log in.*

## 📝 License
This project is open-source and available under the MIT License.
