using Microsoft.EntityFrameworkCore;
using sortIT.Data;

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
    }
}