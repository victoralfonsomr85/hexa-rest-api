using Microsoft.EntityFrameworkCore;
using HexaRestApi.Domain.Entities;
using HexaRestApi.Infrastructure.Persistence;

namespace HexaRestApi.Infrastructure.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly HexaRestDbContext _context;

    public RoleRepository(HexaRestDbContext context)
    {
        _context = context;
    }

    public async Task<List<Role>> GetAllAsync()
    {
        return await _context.Roles
            .Include(r => r.Permissions)
            .ToListAsync();
    }

    public async Task<List<Role>> GetByIdsAsync(IEnumerable<Guid> ids)
    {
        return await _context.Roles
            .Where(r => ids.Contains(r.Id))
            .ToListAsync();
    }
}