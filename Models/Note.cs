using System.ComponentModel.DataAnnotations;

namespace sortIT.Models
{
    public class Note
    {
        [Key]
        public int NoteID { get; set; }

        [Required]
        public int UserID { get; set; }

        [Required]
        [StringLength(150)]
        public string NoteTitle { get; set; } = string.Empty;

        [Required]
        public string OriginalContent { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string InputType { get; set; } = "Text";

        public string? TranscribedContent { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public User User { get; set; } = null!;

        public Summary? Summary { get; set; }

        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}
