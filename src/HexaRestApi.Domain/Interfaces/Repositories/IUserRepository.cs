using HexaRestApi.Domain.Entities;

namespace HexaRestApi.Domain.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task CreateAsync(User user);

    Task UpdateAsync(User user);
    Task<User?> GetByIdAsync(Guid id);
}