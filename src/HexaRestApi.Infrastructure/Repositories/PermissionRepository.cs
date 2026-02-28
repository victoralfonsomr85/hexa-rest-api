using Microsoft.EntityFrameworkCore;
using HexaRestApi.Domain.Entities;
using HexaRestApi.Infrastructure.Persistence;

namespace HexaRestApi.Infrastructure.Repositories;

public class PermissionRepository : IPermissionRepository
{
    private readonly HexaRestDbContext _context;

    public PermissionRepository(HexaRestDbContext context)
    {
        _context = context;
    }

    public async Task<List<Permission>> GetAllAsync()
    {
        return await _context.Permissions.ToListAsync();
    }
}