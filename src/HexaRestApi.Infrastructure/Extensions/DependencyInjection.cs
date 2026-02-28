using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using HexaRestApi.Infrastructure.Persistence;
using HexaRestApi.Domain.Interfaces.Repositories;
using HexaRestApi.Infrastructure.Repositories;
using HexaRestApi.Infrastructure.Security;
using HexaRestApi.Application.Interfaces.Services;
using Microsoft.AspNetCore.Identity;
using HexaRestApi.Domain.Entities;

namespace HexaRestApi.Infrastructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration config)
    {
        services.AddDbContext<HexaRestDbContext>(opt =>
            opt.UseNpgsql(config.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

        return services;
    }
}