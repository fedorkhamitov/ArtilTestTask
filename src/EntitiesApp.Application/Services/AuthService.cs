using CSharpFunctionalExtensions;
using EntitiesApp.Application.Dtos;
using EntitiesApp.Application.Interfaces;
using EntitiesApp.Application.Models.Auth;
using EntitiesApp.Domain.Common;
using EntitiesApp.Domain.Entities;

namespace EntitiesApp.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;
    private readonly IPasswordService _passwordService;

    public AuthService(
        IUserRepository userRepository,
        IJwtService jwtService,
        IPasswordService passwordService)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
        _passwordService = passwordService;
    }

    public async Task<Result<AuthResponse, Error>> LoginAsync(LoginRequest request)
    {
        // Найти пользователя
        var userResult = await _userRepository.GetByUsernameAsync(request.Username);
        if (userResult.IsFailure)
        {
            return Errors.Authentication.InvalidCredentials();
        }

        var user = userResult.Value;

        // Проверить активность
        if (!user.IsActive)
        {
            return Errors.Authentication.UserNotActive();
        }

        // Проверить пароль
        if (!_passwordService.VerifyPassword(request.Password, user.PasswordHash))
        {
            return Errors.Authentication.InvalidCredentials();
        }

        // Сгенерировать токен
        var token = _jwtService.GenerateToken(user);
        var expiresAt = _jwtService.GetExpirationTime();
        var userDto = MapToDto(user);

        return new AuthResponse(token, expiresAt, userDto);
    }

    public async Task<Result<AuthResponse, Error>> RegisterAsync(RegisterRequest request)
    {
        // Проверить существование пользователя
        var existsResult = await _userRepository.ExistsAsync(request.Username, request.Email);
        if (existsResult.IsFailure)
        {
            return existsResult.Error;
        }

        if (existsResult.Value)
        {
            return Errors.Authentication.UserAlreadyExists("username or email");
        }

        // Создать пользователя
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = request.Username,
            Email = request.Email,
            PasswordHash = _passwordService.HashPassword(request.Password),
            Role = UserRole.User, // По умолчанию обычный пользователь
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        var createResult = await _userRepository.CreateAsync(user);
        if (createResult.IsFailure)
        {
            return createResult.Error;
        }

        // Сгенерировать токен для нового пользователя
        var token = _jwtService.GenerateToken(user);
        var expiresAt = _jwtService.GetExpirationTime();
        var userDto = MapToDto(user);

        return new AuthResponse(token, expiresAt, userDto);
    }

    public async Task<Result<bool, Error>> ValidateTokenAsync(string token)
    {
        return _jwtService.ValidateToken(token);
    }

    private static UserDto MapToDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role.ToString(),
            CreatedAt = user.CreatedAt,
            IsActive = user.IsActive
        };
    }
}