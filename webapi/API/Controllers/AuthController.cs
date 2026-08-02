using API.DTOs;
using API.Entities;
using API.Services;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("noteapi/auth")]
public class AuthController : ControllerBase
{
    private readonly ILogger<AuthController> _logger;
    private readonly IUserService _userService;

    public AuthController(IUserService userService, ILogger<AuthController> logger)
    {
        _logger = logger;
        _userService = userService;
    }
    
    [HttpPost("login")]
    public async Task<IResult> Login(LoginDto request)
    {
        var requestModel = request;
        
        try
        {
            return Results.Ok(await _userService.LoginAsync(request));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Results.Unauthorized();
        }
    }
    
    [HttpPost("register")]
    public async Task<IResult> Register([FromBody] RegisterUserDto request)
    {
        try
        {
            var user = await _userService.RegisterAsync(request);
            return Results.Ok(user);
        }
        catch (ArgumentException ex)
        {
            return Results.Unauthorized();
        }
    }
}