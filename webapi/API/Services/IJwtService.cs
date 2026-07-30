using API.Entities;

namespace API.Services;

public interface IJwtService
{
    string GenerateJwtToken(User user);
}