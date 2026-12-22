
using System.ComponentModel.DataAnnotations;

namespace sortIT.Models
{
    public enum TaskPriority
    {
        Low,
        Medium,
        High
    }

    public enum TaskStatus
    {
        Pending,
        Completed
    }

    public class TaskItem
    {
        [Key]
        public int TaskID { get; set; }

        [Required]
        public int NoteID { get; set; }

        [Required]
        public string TaskDescription { get; set; } = string.Empty;

        [StringLength(100)]
        public string? AssignedTo { get; set; }

        public DateTime? DueDate { get; set; }

        public TaskPriority Priority { get; set; } = TaskPriority.Medium;

        public TaskStatus Status { get; set; } = TaskStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Note Note { get; set; } = null!;
    }
}

