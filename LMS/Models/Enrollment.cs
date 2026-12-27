using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace LMS.Models
{
    public class Enrollment
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
        public EnrollmentStatus Status { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; } = null!;
        [ForeignKey("CourseId")]
        public Course Course { get; set; } = null!;
    }
}

