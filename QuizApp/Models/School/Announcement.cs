using System;
using System.ComponentModel.DataAnnotations;

namespace QuizApp.Models.School
{
    public class Announcement
    {
        [Key]
        public int AnnouncementId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public DateTime CreatedDate { get; set; }

        public int CreatedByUserId { get; set; }
        public virtual User CreatedBy { get; set; }
    }
}
