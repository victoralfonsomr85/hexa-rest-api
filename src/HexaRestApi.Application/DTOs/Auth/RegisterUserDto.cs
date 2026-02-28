using System.ComponentModel.DataAnnotations;

namespace HexaRestApi.Application.DTOs.Auth;

public class RegisterUserDto
{
    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = default!;

    [Required]
    [MinLength(6)]
    [MaxLength(100)]
    public string Password { get; set; } = default!;

    public string Department { get; set; } = default!;
    public Guid TenantId { get; set; }
    public List<Guid> RoleIds { get; set; } = new();
}