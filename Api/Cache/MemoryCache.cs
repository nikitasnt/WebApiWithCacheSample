using System.Collections.Concurrent;

namespace Api.Cache;

public class MemoryCache : ICache
{
    private readonly ConcurrentDictionary<int, DtoData> _dict = new();
    
    public DtoData? GetById(int id)
    {
        _dict.TryGetValue(id, out var result);
        return result;
    }

    public IEnumerable<DtoData> GetAll()
    {
        return _dict.Values;
    }

    public bool TrySave(DtoData data)
    {
        data.Created = DateTime.Now;
        data.Updated = DateTime.Now;
        return _dict.TryAdd(data.Id, data);
    }

    public bool TryUpdate(DtoData data)
    {
        if (!_dict.TryGetValue(data.Id, out var old))
        {
            return false;
        }
        data.Created = old.Created;
        data.Updated = DateTime.Now;
        return _dict.TryUpdate(data.Id, data, old);
    }

    public bool TryDelete(int id)
    {
        return _dict.TryRemove(id, out _);
    }
}