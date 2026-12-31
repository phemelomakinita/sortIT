using Microsoft.EntityFrameworkCore;
using sortIT.Data;
using sortIT.Models;

namespace sortIT.Services
{
    public class SummaryService : ISummaryService
    {
        private readonly ApplicationDbContext _context;

        public SummaryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateSummaryAsync(Summary summary)
        {
            await _context.Summaries.AddAsync(summary);

            await _context.SaveChangesAsync();
        }

        public async Task<Summary?> GetSummaryByNoteIdAsync(int noteId)
        {
            return await _context.Summaries
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.NoteID == noteId);
        }
    }
}
