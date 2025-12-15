using System.ComponentModel.DataAnnotations;

namespace QuizApp.Models.School
{
    public class Grade
    {
        [Key]
        public int GradeId { get; set; }

        public int StudentId { get; set; }
        public virtual Student Student { get; set; }

        public int ExamId { get; set; }
        public virtual Exam Exam { get; set; }

        public decimal GradeValue { get; set; }
    }
}
