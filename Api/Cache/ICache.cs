namespace Api.Cache;

public interface ICache
{
    Task<DtoData?> GetByIdAsync(int id);

    Task<IEnumerable<DtoData>> GetAllAsync();

    Task<bool> TrySaveAsync(DtoData data);

    Task<bool> TryUpdateAsync(DtoData data);

    Task<bool> TryDeleteAsync(int id);
}