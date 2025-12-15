using System;
using System.ComponentModel.DataAnnotations;

namespace QuizApp.Models.School
{
    public class Attendance
    {
        [Key]
        public int AttendanceId { get; set; }

        public int StudentId { get; set; }
        public virtual Student Student { get; set; }

        public int CourseId { get; set; }
        public virtual Course Course { get; set; }

        public bool AttendanceStatus { get; set; } // True: Attended, False: Absent
        public DateTime Timestamp { get; set; }
    }
}
