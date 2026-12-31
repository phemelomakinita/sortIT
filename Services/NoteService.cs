using Microsoft.EntityFrameworkCore;
using sortIT.Data;
using sortIT.Models;

namespace sortIT.Services
{
    public class NoteService : INoteService
    {
        private readonly ApplicationDbContext _context;

        public NoteService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Note>> GetAllNotesAsync()
        {
            return await _context.Notes
                .AsNoTracking()
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task CreateNoteAsync(Note note)
        {
            await _context.Notes.AddAsync(note);

            await _context.SaveChangesAsync();
        }

        public async Task<Note?> GetNoteByIdAsync(int id)
        {
            return await _context.Notes
                .AsNoTracking()
                .Include(n => n.Summary)
                .Include(n => n.Tasks)
                .FirstOrDefaultAsync(n => n.NoteID == id);
        }

        public async Task UpdateNoteAsync(Note note)
        {
            _context.Notes.Update(note);

            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteNoteAsync(int id)
        {
            var note = await _context.Notes.FindAsync(id);

            if (note == null)
            {
                return false;
            }

            _context.Notes.Remove(note);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
