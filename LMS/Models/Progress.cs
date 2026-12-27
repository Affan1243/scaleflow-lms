using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace LMS.Models
{
    public class Progress
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public int LessonId { get; set; }
        public bool Completed { get; set; } = false;
        public int WatchedSecs { get; set; } = 0;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("UserId")]
        public User User { get; set; } = null!;
        [ForeignKey("LessonId")]
        public Lesson Lesson { get; set; } = null!;
    }
}

