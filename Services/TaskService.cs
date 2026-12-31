
using Microsoft.EntityFrameworkCore;
using sortIT.Data;
using sortIT.Models;

namespace sortIT.Services
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;

        public TaskService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> GetTotalTaskCountAsync()
        {
            return await _context.Tasks.CountAsync();
        }

        public async Task CreateTasksAsync(List<TaskItem> tasks)
        {
            if (tasks == null || tasks.Count == 0)
            {
                return;
            }

            await _context.Tasks.AddRangeAsync(tasks);

            await _context.SaveChangesAsync();
        }

        public async Task<List<TaskItem>> GetTasksByNoteIdAsync(int noteId)
        {
            return await _context.Tasks
                .AsNoTracking()
                .Where(t => t.NoteID == noteId)
                .OrderBy(t => t.DueDate)
                .ToListAsync();
        }

        public async Task<bool> ToggleTaskStatusAsync(int taskId)
        {
            var task = await _context.Tasks.FindAsync(taskId);

            if (task == null)
            {
                return false;
            }

            task.Status = task.Status == sortIT.Models.TaskStatus.Pending
            ? sortIT.Models.TaskStatus.Completed
            : sortIT.Models.TaskStatus.Pending;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
