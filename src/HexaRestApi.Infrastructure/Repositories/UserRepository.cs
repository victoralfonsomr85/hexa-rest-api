using Microsoft.EntityFrameworkCore;
using HexaRestApi.Domain.Entities;
using HexaRestApi.Domain.Interfaces.Repositories;
using HexaRestApi.Infrastructure.Persistence;

namespace HexaRestApi.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly HexaRestDbContext _db;

    public UserRepository(HexaRestDbContext db)
    {
        _db = db;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _db.Users.FirstOrDefaultAsync(x => x.Email == email);
    }

    public async Task CreateAsync(User user)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(User user)
    {
        _db.Users.Update(user);
        await _db.SaveChangesAsync();
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        return await _db.Users.FirstOrDefaultAsync(x => x.Id == id);
    }
}