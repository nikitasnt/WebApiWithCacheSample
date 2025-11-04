using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;

namespace Api.Cache;

public class RedisCache(IDistributedCache cache) : ICache
{
    public async Task<DtoData?> GetByIdAsync(int id)
    {
        var json = await cache.GetStringAsync(id.ToString());
        return json == null ? null : JsonSerializer.Deserialize<DtoData>(json);
    }

    public Task<IEnumerable<DtoData>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<bool> TrySaveAsync(DtoData data)
    {
        data.Created = DateTime.Now;
        data.Updated = DateTime.Now;
        var json = JsonSerializer.Serialize(data);
        await cache.SetStringAsync(data.Id.ToString(), json);
        return true;
    }

    public async Task<bool> TryUpdateAsync(DtoData data)
    {
        var oldJson = await cache.GetStringAsync(data.Id.ToString());
        if (oldJson == null)
        {
            return false;
        }
        var old = JsonSerializer.Deserialize<DtoData>(oldJson);
        data.Created = old!.Created;
        data.Updated = DateTime.Now;
        var json = JsonSerializer.Serialize(data);
        await cache.SetStringAsync(data.Id.ToString(), json);
        return true;
    }

    public async Task<bool> TryDeleteAsync(int id)
    {
        var json = await cache.GetStringAsync(id.ToString());
        if (json == null)
        {
            return false;
        }
        await cache.RemoveAsync(id.ToString());
        return true;
    }
}