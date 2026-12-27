using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace LMS.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }
        public int InstructorId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string ThumbnailUrl { get; set; } = string.Empty;
        public CourseStatus Status { get; set; } = CourseStatus.PendingReview;
        public string ReviewNote { get; set; } = string.Empty; // Admin rejection reason
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


        [ForeignKey("InstructorId")]
        public User Instructor { get; set; }
        public ICollection<Section> Sections { get; set; } = new List<Section>();
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public ICollection<Certificate> Certificates { get; set; } = new List<Certificate>();
    }
}
