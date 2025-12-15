using System;
using System.ComponentModel.DataAnnotations;

namespace QuizApp.Models.School
{
    public class StudentSubmission
    {
        [Key]
        public int SubmissionId { get; set; }

        public int StudentId { get; set; }
        public virtual Student Student { get; set; }

        public int ExamId { get; set; }
        public virtual Exam Exam { get; set; }

        [StringLength(500)]
        public string AnswerPdfPath { get; set; }

        public DateTime SubmittedDate { get; set; }

        public decimal? Grade { get; set; }

        public bool IsGraded { get; set; }
    }
}
