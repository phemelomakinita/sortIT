using sortIT.Models;

namespace sortIT.Services
{
    public interface INoteService
    {
        Task<Note?> GetNoteByIdAsync(int id);
        Task CreateNoteAsync(Note note);
        Task<List<Note>> GetAllNotesAsync();
        Task UpdateNoteAsync(Note note);
        Task<bool> DeleteNoteAsync(int id);
    }
}
