using System.ComponentModel.DataAnnotations;

namespace sortIT.Models
{
    public class Summary
    {
        [Key]
        public int SummaryID { get; set; }

        [Required]
        public int NoteID { get; set; }

        [Required]
        public string SummaryContent { get; set; } = string.Empty;

        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Note Note { get; set; } = null!;
    }
}
