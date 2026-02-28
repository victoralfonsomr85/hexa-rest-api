using HexaRestApi.Domain.Entities;
using HexaRestApi.Infrastructure.Persistence;
using HexaRestApi.Seeder.Seeders;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        var config = context.Configuration; // IConfiguration real

        services.AddDbContext<HexaRestDbContext>(options =>
            options.UseNpgsql(config.GetConnectionString("DefaultConnection")));

        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
    })
    .Build();

using var scope = host.Services.CreateScope();
var db = scope.ServiceProvider.GetRequiredService<HexaRestDbContext>();
var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

Console.WriteLine("🌱 Running seeders...");

await AdminSeeder.SeedAsync(db, passwordHasher);

Console.WriteLine("✅ Seeders finished");