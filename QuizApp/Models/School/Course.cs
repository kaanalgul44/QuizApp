using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuizApp.Models.School
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required]
        [StringLength(50)]
        public string CourseName { get; set; }

        public int? DepartmentId { get; set; }
        public virtual Department Department { get; set; }

        public int? TeacherId { get; set; }
        public virtual Teacher Teacher { get; set; }

        public virtual ICollection<Enrollment> Enrollments { get; set; }
        public virtual ICollection<Exam> Exams { get; set; }
    }
}
