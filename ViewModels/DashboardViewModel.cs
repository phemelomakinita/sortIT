using sortIT.Models;

namespace sortIT.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalNotes { get; set; }

        public int TotalTasks { get; set; }

        public List<Note> RecentNotes { get; set; } = new();
    }
}