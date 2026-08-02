using API.DTOs;
using API.Entities;

namespace API.Services;

public interface IUserService
{
    Task<AuthResponseDto> RegisterAsync(RegisterUserDto registerUserDto);
    Task<AuthResponseDto> LoginAsync(LoginDto loginUserDto);
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
    string GenerateJwtToken(User user);
}