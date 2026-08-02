using System.Security.Claims;
using API.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Endpoints.Notes;

public class GetNotes
{
    
}

public static class GetNotesByUserIdEndpoint
{
    public static void MapEndpoint(WebApplication app)
    {
        app.MapGet("/noteapi/notes", Handle);
    }

    private static async Task<IResult> Handle(
        HttpContext httpContext,
        INoteService noteService)//.RequireAuthorization()
    {
        var userId = int.Parse(httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new InvalidOperationException());
        var notes = await noteService.GetNotesAsync(userId);
        return Results.Ok(notes);
    }
    
}