namespace HexaRestApi.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string Department { get; set; }

    public Guid TenantId { get; set; }

    private readonly List<Role> _roles = new();
    public IReadOnlyCollection<Role> Roles => _roles.AsReadOnly();

    private User() { } // EF

    public User(Guid id, string email, string passwordHash, string department, Guid tenantId)
    {
        Id = id;
        Email = email;
        PasswordHash = passwordHash;
        Department = department;
        TenantId = tenantId;
    }

    public void AssignRoles(IEnumerable<Role> roles)
    {
        _roles.Clear();
        _roles.AddRange(roles);
    }

        public void AddRole(Role role)
    {
        if (_roles.Any(r => r.Id == role.Id))
            return;

        _roles.Add(role);
    }

    public void ClearRoles()
    {
        _roles.Clear();
    }
}