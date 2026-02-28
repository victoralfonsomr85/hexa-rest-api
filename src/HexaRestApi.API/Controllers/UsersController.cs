using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace HexaRestApi.API.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{

    public UsersController()
    {
    }

    [Authorize]
    [HttpGet("perfil")]
    public async Task<IActionResult> Perfil()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        if (userId == null)
            return Unauthorized();

        var usuario = new
        {
            Id = userId,
            Email = User.FindFirstValue(ClaimTypes.Email) ?? User.FindFirstValue(JwtRegisteredClaimNames.Email)
        };

        if (usuario == null)
            return NotFound();

        return Ok(new
        {
            usuario.Id,
            usuario.Email
        });
    }

    [Authorize(Roles = "Admin,User")]
    [HttpGet("admin-data")]
    public IActionResult AdminData()
    {
        return Ok("Solo Admin puede ver esto");
    }

    [Authorize(Policy = "CanEditUsers")]
    [HttpPut("{id}")]
    public IActionResult UpdateUser(Guid id)
    {
        return Ok();
    }

    [Authorize(Policy = "HRDepartmentOnly")]
    [HttpPut("d/{id}")]
    public IActionResult UpdateUserw(Guid id)
    {
        return Ok();
    }
}