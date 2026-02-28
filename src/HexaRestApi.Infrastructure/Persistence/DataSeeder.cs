using HexaRestApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HexaRestApi.Infrastructure.Persistence;

public static class DataSeeder
{
    public static void Seed(this ModelBuilder modelBuilder)
    {
        // 🔹 Permisos de ejemplo
        // ============================
        // GUIDS FIJOS
        // ============================
        var permCreateUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var permEditUserId   = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var permViewUserId   = Guid.Parse("33333333-3333-3333-3333-333333333333");

        var roleAdminId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        var roleUserId  = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

        // ============================
        // PERMISSIONS
        // ============================
        modelBuilder.Entity<Permission>().HasData(
            new Permission(
                permCreateUserId,
                "users.create",
                "Crear usuarios"
            ),
            new Permission(
                permEditUserId,
                "users.edit",
                "Editar usuarios"
            ),
            new Permission(
                permViewUserId,
                "users.view",
                "Ver usuarios"
            )
        );

        // ============================
        // ROLES
        // ============================
        modelBuilder.Entity<Role>().HasData(
            new Role(
                roleAdminId,
                "Admin",
                "Administrador del sistema",
                "Administrador")
            ,
            new Role(
                roleUserId,
                "User",
                "Usuario normal",
                "Usuario")
        );
        // ============================
        // ROLE ↔ PERMISSION
        // ============================
modelBuilder.Entity("role_permissions").HasData(
    new { RoleId = roleAdminId, PermissionId = permCreateUserId },
    new { RoleId = roleAdminId, PermissionId = permEditUserId },
    new { RoleId = roleAdminId, PermissionId = permViewUserId },
    new { RoleId = roleUserId,  PermissionId = permViewUserId }
);
    }
}