using CSharpFunctionalExtensions;
using EntitiesApp.Application.Models.Auth;
using EntitiesApp.Domain.Common;

namespace EntitiesApp.Application.Interfaces;

public interface IAuthService
{
    Task<Result<AuthResponse, Error>> LoginAsync(LoginRequest request);
    Task<Result<AuthResponse, Error>> RegisterAsync(RegisterRequest request);
    Task<Result<bool, Error>> ValidateTokenAsync(string token);
}