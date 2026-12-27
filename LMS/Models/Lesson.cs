using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace LMS.Models
{
    public class Lesson
    {
        [Key]
        public int Id { get; set; }
        public int SectionId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string VideoUrl { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int DurationSecs { get; set; }
        public int OrderIndex { get; set; }

        [ForeignKey("SectionId")]
        public Section Section { get; set; } = null!;
        public ICollection<Progress> ProgressRecords { get; set; } = new List<Progress>();
    }
}

