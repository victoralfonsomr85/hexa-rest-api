using HexaRestApi.Domain.Entities;

public interface IRoleRepository
{
    Task<List<Role>> GetAllAsync();
    Task<List<Role>> GetByIdsAsync(IEnumerable<Guid> ids);
}