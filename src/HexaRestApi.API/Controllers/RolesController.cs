using Microsoft.AspNetCore.Mvc;
using HexaRestApi.Application.UseCases.Auth;
using HexaRestApi.Application.DTOs.Auth;

namespace HexaRestApi.API.Controllers;

[ApiController]
[Route("api/roles")]
public class RolesController : ControllerBase
{
    private readonly IRoleRepository _repository;

    public RolesController(IRoleRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var roles = await _repository.GetAllAsync();

        var result = roles.Select(r => new
        {
            r.Id,
            r.Name,
            r.Description
        });

        return Ok(result);
    }
}