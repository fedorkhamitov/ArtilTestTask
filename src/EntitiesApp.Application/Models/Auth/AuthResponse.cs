using EntitiesApp.Application.Dtos;

namespace EntitiesApp.Application.Models.Auth;

public record AuthResponse(
    string Token,
    DateTime ExpiresAt, 
    UserDto User
);