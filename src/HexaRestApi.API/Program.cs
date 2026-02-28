using HexaRestApi.Infrastructure.Extensions;
using HexaRestApi.Application.UseCases.Auth;
using Microsoft.OpenApi.Models;
using HexaRestApi.Infrastructure.Security;
using HexaRestApi.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using HexaRestApi.Domain.Entities;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "HexaRestApi",
        Version = "v1"
    });

    // 🔐 Configuración JWT
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingresa el token JWT así: Bearer {tu_token}"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});


// Infrastructure (DB, Repos, JWT Services, AuthService)
builder.Services.AddInfrastructure(builder.Configuration);

// JWT Auth
builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanEditUsers", policy =>
        policy.Requirements.Add(
            new PermissionRequirement("users.edit")));

    options.AddPolicy("CanDeleteUsers", policy =>
        policy.Requirements.Add(
            new PermissionRequirement("users.delete")));

    options.AddPolicy("HRDepartmentOnly", policy =>
    policy.RequireClaim("Department", "HR"));
});

builder.Services.AddSingleton<IAuthorizationHandler, PermissionHandler>();

// UseCases (Application Core)
builder.Services.AddScoped<RegisterUserUseCase>();
builder.Services.AddScoped<LoginUseCase>();

builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapHealthChecks("/health");
/*
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<HexaRestDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

    await AdminSeeder.SeedAsync(context, hasher);
}
*/
// Swagger
if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();