using Microsoft.AspNetCore.Mvc;
using HexaRestApi.Application.UseCases.Auth;
using HexaRestApi.Application.DTOs.Auth;

namespace HexaRestApi.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly RegisterUserUseCase _registerUseCase;
    private readonly LoginUseCase _loginUseCase;

    public AuthController(
        RegisterUserUseCase registerUseCase,
        LoginUseCase loginUseCase)
    {
        _registerUseCase = registerUseCase;
        _loginUseCase = loginUseCase;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserDto dto)
    {
        await _registerUseCase.ExecuteAsync(dto);
        return Ok(new { message = "User registered successfully" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var token = await _loginUseCase.ExecuteAsync(dto);
        return Ok(new { token });
    }
}