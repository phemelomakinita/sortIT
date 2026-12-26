using System.ComponentModel.DataAnnotations;

namespace sortIT.ViewModels
{
    public class EditNoteViewModel
    {
        public int NoteID { get; set; }

        [Required(ErrorMessage = "Please enter a note title.")]
        [StringLength(150)]
        public string NoteTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your note content.")]
        public string OriginalContent { get; set; } = string.Empty;
    }
}
