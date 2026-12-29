namespace sortIT.DTOs
{
    public class NoteProcessingResultDto
    {
        public string Summary { get; set; } = string.Empty;

        public List<ExtractedTaskDto> Tasks { get; set; } = new();
    }
}