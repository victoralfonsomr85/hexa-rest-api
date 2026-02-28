using HexaRestApi.Domain.Entities;
using HexaRestApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace HexaRestApi.Infrastructure.Persistence;

public static class AdminSeeder2
{
    public static async Task SeedAsync(HexaRestDbContext context,IPasswordHasher<User> passwordHasher)    
    {
        var adminEmail = "admin@local.com";

        if (await context.Users.AnyAsync(u => u.Email == adminEmail))
            return;

        var adminRoleId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

        var adminRole = await context.Roles
            .FirstOrDefaultAsync(r => r.Id == adminRoleId);

        if (adminRole is null)
            throw new Exception("Admin role not found");

        var adminUser = new User
        (
            Guid.NewGuid(),
            adminEmail,
            "",
            "IT",
            Guid.NewGuid()
        );

        var passwordHash = passwordHasher.HashPassword(adminUser, "Admin123!");
        adminUser.CreatedAt = DateTime.UtcNow;
        adminUser.PasswordHash=passwordHash;

        adminUser.AddRole(adminRole);

        context.Users.Add(adminUser);
        await context.SaveChangesAsync();
    }
}