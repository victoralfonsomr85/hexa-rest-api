using Microsoft.EntityFrameworkCore;
using HexaRestApi.Domain.Entities;

namespace HexaRestApi.Infrastructure.Persistence;

public class HexaRestDbContext : DbContext
{
    public HexaRestDbContext(DbContextOptions<HexaRestDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();

       public DbSet<Permission> Permissions => Set<Permission>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");

            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Email).IsUnique();

            entity.Property(x => x.Email).IsRequired();
            entity.Property(x => x.PasswordHash).IsRequired();
            entity.Property(x => x.Department).IsRequired();
            entity.Property(x => x.CreatedAt).IsRequired();
            entity.Property(x => x.TenantId).IsRequired();

        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("roles");

            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).IsRequired();
            entity.Property(x => x.Description).IsRequired();
            

        });

                modelBuilder.Entity<Permission>(entity =>
        {
            entity.ToTable("permissions");

            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).IsRequired();
            entity.Property(x => x.Description).IsRequired();

        });



// USER <-> ROLE
modelBuilder.Entity<User>()
    .HasMany(u => u.Roles)
    .WithMany(r => r.Users)
    .UsingEntity<Dictionary<string, object>>(
        "user_roles",
        j => j
            .HasOne<Role>()
            .WithMany()
            .HasForeignKey("RoleId")
            .OnDelete(DeleteBehavior.Cascade),
        j => j
            .HasOne<User>()
            .WithMany()
            .HasForeignKey("UserId")
            .OnDelete(DeleteBehavior.Cascade),
        j =>
        {
            j.HasKey("UserId", "RoleId");
            j.ToTable("user_roles");
        });


// ROLE <-> PERMISSION
modelBuilder.Entity<Role>()
    .HasMany(r => r.Permissions)
    .WithMany(p => p.Roles)
    .UsingEntity<Dictionary<string, object>>(
        "role_permissions",
        j => j
            .HasOne<Permission>()
            .WithMany()
            .HasForeignKey("PermissionId")
            .OnDelete(DeleteBehavior.Cascade),
        j => j
            .HasOne<Role>()
            .WithMany()
            .HasForeignKey("RoleId")
            .OnDelete(DeleteBehavior.Cascade),
        j =>
        {
            j.HasKey("RoleId", "PermissionId");
            j.ToTable("role_permissions");
        });


        modelBuilder.Seed();
    }
}