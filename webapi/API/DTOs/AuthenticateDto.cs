namespace API.DTOs;

public class AuthenticateDto
{
    public string Token { get; set; } = string.Empty;
    public string UserDto { get; set; } = null!;
}