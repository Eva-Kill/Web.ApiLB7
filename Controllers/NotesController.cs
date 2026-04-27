using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Data;
using System.Security.Claims;
using Domain.Entities;  // ✅ Добавить в начало файла

namespace Web.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Весь контроллер требует валидный JWT
public class NotesController : ControllerBase
{
    private readonly AppDbContext _context;

    public NotesController(AppDbContext context) => _context = context;

    private int GetCurrentUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(claim, out var id) ? id : 0;
    }

    [HttpGet]
    public async Task<IActionResult> GetNotes()
    {
        var userId = GetCurrentUserId();
        var notes = await _context.Notes.Where(n => n.UserId == userId).ToListAsync();
        return Ok(notes);
    }

    [HttpGet("admin/all")]
    [Authorize(Roles = "Admin")] // Только роль Admin
    public async Task<IActionResult> GetAllNotes()
    {
        var notes = await _context.Notes.ToListAsync();
        return Ok(notes);
    }

    [HttpPost]
    public async Task<IActionResult> CreateNote([FromBody] CreateNoteDto dto)
    {
        var userId = GetCurrentUserId();
        var note = new Note { Title = dto.Title, Content = dto.Content, UserId = userId };
        _context.Notes.Add(note);
        await _context.SaveChangesAsync();
        return Ok(note);
    }
}

// Вспомогательные классы (можно вынести в Domain/Entities)


public class CreateNoteDto
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}