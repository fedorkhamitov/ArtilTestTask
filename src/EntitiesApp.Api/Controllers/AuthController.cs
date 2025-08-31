using EntitiesApp.Application.Interfaces;
using EntitiesApp.Application.Models.Auth;
using EntitiesApp.Application.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace EntitiesApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        if (result.IsFailure)
            return BadRequest(new ApiResponse(false, null, result.Error.Message, new[] { result.Error.Message }));

        var response = result.Value;
        return Ok(new ApiResponse(true, response, "Login successful"));
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var result = await _authService.RegisterAsync(request);
        if (result.IsFailure)
            return BadRequest(new ApiResponse(false, null, result.Error.Message, new[] { result.Error.Message }));

        var response = result.Value;
        return Ok(new ApiResponse(true, response, "Registration successful"));
    }
}