namespace HexaRestApi.Domain.Entities;

public class Role
{
    public Guid Id { get; set; }
    public String Name { get; set; } = default!;

    public String Description { get; set; } = default!;

    public String DisplayName { get; set; } = default!;

    private readonly List<User> _users = new();

    public ICollection<User> Users => _users;

    private readonly List<Permission> _permissions = new();
    public ICollection<Permission> Permissions => _permissions;

    private Role() { }

    public Role(Guid id, string name, string description, string displayName)
    {
        Id = id;
        Name = name;
        Description = description;
        DisplayName = displayName;
    }
}