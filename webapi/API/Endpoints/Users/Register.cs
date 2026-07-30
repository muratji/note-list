using API.DTOs;
using API.Entities;
using API.Services;
using Microsoft.AspNetCore.Mvc;

namespace API;


public class Register //: IEndpoint
{
    public static void MapEndpoint(WebApplication app)
    {
        app.MapPost("/noteapi/users/register", Handle);
    }

    private static async Task<IResult> Handle(
        [FromBody] RegisterUserDto request, 
        UserService userService)
    {
        try
        {
            var user = await userService.RegisterAsync(request);
            return Results.Ok(user);
        }
        catch (ArgumentException ex)
        {
            return Results.Unauthorized();
        }
        
    }
}