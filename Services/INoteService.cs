using sortIT.Models;

namespace sortIT.Services
{
    public interface INoteService
    {
        Task<List<Note>> GetAllNotesAsync();
    }
}
