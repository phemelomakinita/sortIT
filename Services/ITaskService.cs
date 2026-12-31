
using sortIT.Models;

namespace sortIT.Services
{
    public interface ITaskService
    {
        Task<bool> ToggleTaskStatusAsync(int taskId);
        Task<int> GetTotalTaskCountAsync();

        Task CreateTasksAsync(List<TaskItem> tasks);

        Task<List<TaskItem>> GetTasksByNoteIdAsync(int noteId);
    }
}
