using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuizApp.Models.School
{
    public class Teacher
    {
        [Key]
        public int TeacherId { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [Required]
        [StringLength(50)]
        public string Surname { get; set; }

        public int? DepartmentId { get; set; }
        public virtual Department Department { get; set; }

        // Link to User for Auth
        public int? UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        // Admin approval system
        public bool IsApproved { get; set; }

        public virtual ICollection<Course> Courses { get; set; }
    }
}
