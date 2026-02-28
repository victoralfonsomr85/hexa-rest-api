using HexaRestApi.Domain.Interfaces.Repositories;
using HexaRestApi.Application.Interfaces.Services;
using HexaRestApi.Application.DTOs.Auth;

namespace HexaRestApi.Application.UseCases.Auth;

public class LoginUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly IAuthService _authService;

    public LoginUseCase(IUserRepository userRepository, IAuthService authService)
    {
        _userRepository = userRepository;
        _authService = authService;
    }

    public async Task<string> ExecuteAsync(LoginDto dto)
    {
        var user = await _userRepository.GetByEmailAsync(dto.Email);
        if (user == null)
            throw new Exception("Invalid credentials");

        return await _authService.LoginAsync(dto);
    }
}