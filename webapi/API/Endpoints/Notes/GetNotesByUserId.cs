using API.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace API;

public class GetNotesByUserId
{
    
}

public static class GetNotesByUserIdEndpoint
{
    public static void MapEndpoint(WebApplication app)
    {
        app.MapGet("/noteapi/notes/{userId}", Handle);
    }

    private static async Task<IResult> Handle(
        [FromRoute] string userId,
        HttpContext context)
    {
        return Results.Content("Bonjour : " + userId);
    }
}