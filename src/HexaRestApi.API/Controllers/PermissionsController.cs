using Microsoft.AspNetCore.Mvc;
using HexaRestApi.Application.UseCases.Auth;
using HexaRestApi.Application.DTOs.Auth;

namespace HexaRestApi.API.Controllers;

[ApiController]
[Route("api/permissions")]
public class PermissionsController : ControllerBase
{
    private readonly IPermissionRepository _repository;

    public PermissionsController(IPermissionRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var permissions = await _repository.GetAllAsync();

        var result = permissions.Select(p => new
        {
            p.Id,
            p.Name,
            p.Description
        });

        return Ok(result);
    }
}