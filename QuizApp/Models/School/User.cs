using System.ComponentModel.DataAnnotations;

namespace QuizApp.Models.School
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; } // In a real app, hash this. For this demo, we might store plain or simple hash.

        [Required]
        public string Role { get; set; } // "Admin", "Teacher", "Student"
    }
}
