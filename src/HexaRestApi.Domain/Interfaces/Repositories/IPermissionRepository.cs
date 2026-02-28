using HexaRestApi.Domain.Entities;

public interface IPermissionRepository
{
    Task<List<Permission>> GetAllAsync();
}