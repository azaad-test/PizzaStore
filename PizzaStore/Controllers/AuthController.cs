using Microsoft.AspNetCore.Mvc;
using PizzaStore.Application.DTOs;
using PizzaStore.Application.Interfaces;

namespace PizzaStore.Controllers;

[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequestDto dto)
    {
        var response = await _authService.RegisterAsync(dto);
        return response is not null
            ? Ok(response)
            : BadRequest(new { error = "Username is already taken." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto dto)
    {
        var response = await _authService.LoginAsync(dto);
        return response is not null
            ? Ok(response)
            : Unauthorized();
    }
}