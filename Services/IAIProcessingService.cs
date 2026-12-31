using sortIT.DTOs;

namespace sortIT.Services
{
    public interface IAIProcessingService
    {
        Task<NoteProcessingResultDto> ProcessNoteAsync(string noteContent, DateTime referenceDate);
    }
}
