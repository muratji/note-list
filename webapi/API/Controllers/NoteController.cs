using System.Security.Claims;
using API.DTOs;
using API.Entities;
using API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("noteapi/notes")]
[Authorize]
public class NoteController(INoteService _noteService, ILogger<NoteController> _logger) : ControllerBase
{
    
    private int GetUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

    [HttpPost]
    public async Task<ActionResult<NoteDto>> Create([FromBody] CreateNoteDto createNoteDto)
    {
        var notes = await _noteService.CreateAsysnc(createNoteDto, GetUserId());
        
        try
        {
            return Results.Ok(await noteService.Add(request));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Results.Unauthorized();
        }
    }
}