using System.Collections.Concurrent;

namespace Api.Cache;

public class MemoryCache : ICache
{
    private readonly ConcurrentDictionary<int, DtoData> _dict = new();
    
    public Task<DtoData?> GetByIdAsync(int id)
    {
        _dict.TryGetValue(id, out var result);
        return Task.FromResult(result);
    }

    public Task<IEnumerable<DtoData>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<DtoData>>(_dict.Values);
    }

    public Task<bool> TrySaveAsync(DtoData data)
    {
        data.Created = DateTime.Now;
        data.Updated = DateTime.Now;
        return Task.FromResult(_dict.TryAdd(data.Id, data));
    }

    public Task<bool> TryUpdateAsync(DtoData data)
    {
        if (!_dict.TryGetValue(data.Id, out var old))
        {
            return Task.FromResult(false);
        }
        data.Created = old.Created;
        data.Updated = DateTime.Now;
        return Task.FromResult(_dict.TryUpdate(data.Id, data, old));
    }

    public Task<bool> TryDeleteAsync(int id)
    {
        return Task.FromResult(_dict.TryRemove(id, out _));
    }
}