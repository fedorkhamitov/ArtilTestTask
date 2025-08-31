using EntitiesApp.Domain.Entities;

namespace EntitiesApp.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
    DateTime GetExpirationTime();
    bool ValidateToken(string token);
}