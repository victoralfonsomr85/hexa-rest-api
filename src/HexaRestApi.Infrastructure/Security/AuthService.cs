using HexaRestApi.Application.Interfaces.Services;
using HexaRestApi.Domain.Entities;
using HexaRestApi.Domain.Interfaces.Repositories;
using HexaRestApi.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using HexaRestApi.Application.DTOs.Auth;

namespace HexaRestApi.Infrastructure.Security;

public class AuthService : IAuthService
{
    private readonly IUserRepository _repo;
    private readonly PasswordHasher<User> _passwordHasher;
    private readonly JwtTokenService _jwt;

    private readonly IRoleRepository _roleRepository;

    public AuthService(IUserRepository repo, JwtTokenService jwt, IRoleRepository roleRepository)
    {
        _repo = repo;
        _passwordHasher = new PasswordHasher<User>();
        _jwt = jwt;
        _roleRepository = roleRepository;
    }

    public async Task RegisterAsync(RegisterUserDto dto)
    {

        if (await _repo.GetByEmailAsync(dto.Email) != null)
            throw new Exception("El usuario ya existe");

        var roles = await _roleRepository.GetByIdsAsync(dto.RoleIds);

        var passwordHash = _passwordHasher.HashPassword(null!, dto.Password);

        var user = new User(Guid.NewGuid(),dto.Email, passwordHash, dto.Department, dto.TenantId);

        user.AssignRoles(roles);

        await _repo.CreateAsync(user);
    }

    public async Task<User> UpdateUserAsync(UpdateUserDto dto)
    {
        var user = await _repo.GetByIdAsync(dto.Id);
        if (user == null) throw new Exception("Usuario no encontrado");

        if (dto.Department != null) user.Department = dto.Department;

        if (dto.RoleIds != null)
        {
            var roles = await _roleRepository.GetByIdsAsync(dto.RoleIds);
            user.AssignRoles(roles);
        }

        await _repo.UpdateAsync(user);
        return user;
    }

    public async Task<string> LoginAsync(LoginDto dto)
    {
        var user = await _repo.GetByEmailAsync(dto.Email);
        if (user == null)
            throw new Exception("Invalid credentials");



        var result = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            dto.Password
        );


        if (result == PasswordVerificationResult.Failed)
            throw new Exception("Invalid credentials");

        return _jwt.GenerateToken(user);
    }
}