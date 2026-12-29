using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using sortIT.Models;
using sortIT.Services;
using sortIT.ViewModels;

namespace sortIT.Controllers;

public class HomeController : Controller
{
    private readonly INoteService _noteService;
    private readonly ITaskService _taskService;
    private readonly IAIProcessingService _aiProcessingService;

    public HomeController(
    INoteService noteService,
    ITaskService taskService,
    IAIProcessingService aiProcessingService)
    {
        _noteService = noteService;
        _taskService = taskService;
        _aiProcessingService = aiProcessingService;
    }

    public async Task<IActionResult> Index()
    {
        var notes = await _noteService.GetAllNotesAsync();

        var totalTasks = await _taskService.GetTotalTaskCountAsync();

        var viewModel = new DashboardViewModel
        {
            TotalNotes = notes.Count,
            TotalTasks = totalTasks,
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

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var note = await _noteService.GetNoteByIdAsync(id);

        if (note == null)
        {
            return NotFound();
        }

        return View(note);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var note = await _noteService.GetNoteByIdAsync(id);

        if (note == null)
        {
            return NotFound();
        }

        var viewModel = new EditNoteViewModel
        {
            NoteID = note.NoteID,
            NoteTitle = note.NoteTitle,
            OriginalContent = note.OriginalContent
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditNoteViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var note = await _noteService.GetNoteByIdAsync(model.NoteID);

        if (note == null)
        {
            return NotFound();
        }

        note.NoteTitle = model.NoteTitle;
        note.OriginalContent = model.OriginalContent;

        await _noteService.UpdateNoteAsync(note);

        return RedirectToAction(nameof(Details), new { id = note.NoteID });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _noteService.DeleteNoteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> TestAI()
    {
        var result = await _aiProcessingService.ProcessNoteAsync(
            "Team meeting: Sarah must finish the report by Friday. " +
            "John will update the website.");

        return Json(result);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
