namespace HexaRestApi.Application.DTOs.Auth;
public class UpdateUserDto
{
    public Guid Id { get; set; }
    public string? Department { get; set; }
    public List<Guid>? RoleIds { get; set; }
}