using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using sortIT.Models;
using sortIT.Services;
using sortIT.ViewModels;

namespace sortIT.Controllers;

public class HomeController : Controller
{
    private readonly INoteService _noteService;

    public HomeController(INoteService noteService)
    {
        _noteService = noteService;
    }

    public async Task<IActionResult> Index()
    {
        var notes = await _noteService.GetAllNotesAsync();

        var viewModel = new DashboardViewModel
        {
            TotalNotes = notes.Count,
            TotalTasks = 0,
            RecentNotes = notes.Take(5).ToList()
        };

        return View(viewModel);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateNoteViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var note = new Note
        {
            UserID = 1,
            NoteTitle = model.NoteTitle,
            OriginalContent = model.OriginalContent,
            InputType = "Text"
        };

        await _noteService.CreateNoteAsync(note);

        return RedirectToAction(nameof(Index));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
