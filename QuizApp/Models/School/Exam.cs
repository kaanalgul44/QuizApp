using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuizApp.Models.School
{
    public class Exam
    {
        [Key]
        public int ExamId { get; set; }

        [Required]
        [StringLength(100)]
        public string ExamTitle { get; set; }

        public DateTime ExamDate { get; set; }

        public DateTime? Deadline { get; set; }

        [StringLength(500)]
        public string PdfPath { get; set; }

        public int CourseId { get; set; }
        public virtual Course Course { get; set; }

        public virtual ICollection<Grade> Grades { get; set; }
        public virtual ICollection<StudentSubmission> Submissions { get; set; }
    }
}
