using sortIT.Models;

namespace sortIT.Services
{
    public interface INoteService
    {
        Task CreateNoteAsync(Note note);
        Task<List<Note>> GetAllNotesAsync();
    }
}
