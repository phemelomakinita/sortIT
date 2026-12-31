
using sortIT.Models;

namespace sortIT.Services
{
    public interface ISummaryService
    {
        Task CreateSummaryAsync(Summary summary);

        Task<Summary?> GetSummaryByNoteIdAsync(int noteId);
    }
}
