
using sortIT.Models;

namespace sortIT.Services
{
    public interface INoteProcessingService
    {
        Task ProcessNoteAsync(Note note);
    }
}
