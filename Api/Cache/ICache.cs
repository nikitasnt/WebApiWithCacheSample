namespace Api.Cache;

public interface ICache
{
    Task<DtoData?> GetByIdAsync(int id);

    Task<bool> TrySaveAsync(DtoData data);

    Task<bool> TryUpdateAsync(DtoData data);

    Task<bool> TryDeleteAsync(int id);
}