using HexaRestApi.Domain.Entities;
using HexaRestApi.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HexaRestApi.Seeder.Seeders;

public static class AdminSeeder
{
    public static async Task SeedAsync(
        HexaRestDbContext context,
        IPasswordHasher<User> passwordHasher)
    {
        var adminEmail = "admin@local.com";

        if (await context.Users.AnyAsync(u => u.Email == adminEmail))
            return;

        var adminRoleId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

        var adminRole = await context.Roles
            .FirstOrDefaultAsync(r => r.Id == adminRoleId);

        if (adminRole is null)
            throw new Exception("Admin role not found");

        // Constructor fuerte del dominio (DDD real)
        var adminUser = new User(
            Guid.NewGuid(),     // id
            adminEmail,         // email
            "",                 // passwordHash (temporal)
            "IT",               // fullName
            Guid.NewGuid()      // roleId raíz (según tu modelo)
        );

        // Hash real
        var passwordHash = passwordHasher.HashPassword(adminUser, "Admin123!");

        // Campos de dominio
        adminUser.CreatedAt = DateTime.UtcNow;
        adminUser.PasswordHash = passwordHash;

        // Relación de dominio
        adminUser.AddRole(adminRole);

        context.Users.Add(adminUser);
        await context.SaveChangesAsync();
    }
}