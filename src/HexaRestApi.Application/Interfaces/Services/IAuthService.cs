
using HexaRestApi.Application.DTOs.Auth;

namespace HexaRestApi.Application.Interfaces.Services;

public interface IAuthService
{
    Task<string> LoginAsync(LoginDto dto);
    Task RegisterAsync(RegisterUserDto dto);
}