using HexaRestApi.Domain.Entities;
using HexaRestApi.Domain.Interfaces.Repositories;
using HexaRestApi.Application.Interfaces.Services;
using HexaRestApi.Application.DTOs.Auth;

namespace HexaRestApi.Application.UseCases.Auth;

public class RegisterUserUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly IAuthService _authService;
    

    public RegisterUserUseCase(IUserRepository userRepository, IAuthService authService)
    {
        _userRepository = userRepository;
        _authService = authService;
    }

    public async Task ExecuteAsync(RegisterUserDto dto)
    {
        var existing = await _userRepository.GetByEmailAsync(dto.Email);
        if (existing != null)
            throw new Exception("User already exists");

        await _authService.RegisterAsync(dto);
    }
}