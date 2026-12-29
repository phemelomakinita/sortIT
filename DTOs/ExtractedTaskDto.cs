namespace sortIT.DTOs
{
    public class ExtractedTaskDto
    {
        public string Description { get; set; } = string.Empty;

        public string? AssignedTo { get; set; }

        public string? DueDate { get; set; }

        public string? Priority { get; set; }
    }
}
