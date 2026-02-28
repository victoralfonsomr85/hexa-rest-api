namespace HexaRestApi.Domain.Entities;

public class Permission
{
    public Guid Id { get; set; }
    public String Name { get; set; } = default!;
    public String Description { get; set; } = default!;

    private readonly List<Role> _roles = new();
    public ICollection<Role> Roles => _roles;

    private Permission() { }

    public Permission(Guid id,string name, string description)
    {
        Id = id;
        Name = name;
        Description = description;
    }
}