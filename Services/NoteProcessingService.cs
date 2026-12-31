using sortIT.Models;

namespace sortIT.Services
{
    public class NoteProcessingService : INoteProcessingService
    {
        private readonly IAIProcessingService _aiProcessingService;
        private readonly ISummaryService _summaryService;
        private readonly ITaskService _taskService;
        private readonly IDueDateParser _dueDateParser;

        public NoteProcessingService(
            IAIProcessingService aiProcessingService,
            ISummaryService summaryService,
            ITaskService taskService,
            IDueDateParser dueDateParser)
        {
            _aiProcessingService = aiProcessingService;
            _summaryService = summaryService;
            _taskService = taskService;
            _dueDateParser = dueDateParser;
        }

        public async Task ProcessNoteAsync(Note note)
        {
            var result = await _aiProcessingService.ProcessNoteAsync(note.OriginalContent, note.CreatedAt);

            var summary = new Summary
            {
                NoteID = note.NoteID,
                SummaryContent = result.Summary
            };

            await _summaryService.CreateSummaryAsync(summary);

            var tasks = result.Tasks.Select(task => new TaskItem
            {
                NoteID = note.NoteID,
                TaskDescription = task.Description,
                AssignedTo = task.AssignedTo,
                Priority = Enum.TryParse<TaskPriority>(
                    task.Priority, true, out var priority)
                    ? priority
                    : TaskPriority.Medium,
                DueDate = _dueDateParser.Parse(
                    task.DueDate, note.CreatedAt),
                Status = sortIT.Models.TaskStatus.Pending
            }).ToList();

            await _taskService.CreateTasksAsync(tasks);
        }
    }
}