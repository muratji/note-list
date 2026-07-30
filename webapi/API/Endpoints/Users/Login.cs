using API.DTOs;
using API.Extensions;
using API.Services;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace API;

public class Login
{
    public static void MapEndpoint(WebApplication app)
    {
        app.MapPost("/noteapi/users/login", Handle);
    }

    private static async Task<IResult> Handle(
        [FromBody] LoginDto request,
        UserService userService)
    {
        try
        {
            return Results.Ok(await userService.LoginAsync(request));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Results.Unauthorized(ex.Message);
        }
    }
}