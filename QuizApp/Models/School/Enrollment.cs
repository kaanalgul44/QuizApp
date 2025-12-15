using System;
using System.ComponentModel.DataAnnotations;

namespace QuizApp.Models.School
{
    public class Enrollment
    {
        [Key]
        public int EnrollmentId { get; set; }

        public int CourseId { get; set; }
        public virtual Course Course { get; set; }

        public int StudentId { get; set; }
        public virtual Student Student { get; set; }

        public DateTime EnrollmentDate { get; set; }

        public int AttendedClasses { get; set; } = 0;
        public int TotalClasses { get; set; } = 0;
    }
}
