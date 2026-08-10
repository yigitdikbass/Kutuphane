using Business.Abstract;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace Business.Concrete;

public class RedisCacheService : ICacheService
{
    private readonly IDistributedCache _cache;

    public RedisCacheService(IDistributedCache cache)
    {
        _cache = cache;
    }

    public async Task<T?> GetAsync<T>(string key) where T : class
    {
        var cachedJson = await _cache.GetStringAsync(key);
        if (string.IsNullOrEmpty(cachedJson))
            return null;

        try
        {
            return JsonSerializer.Deserialize<T>(cachedJson);
        }
        catch (JsonException)
        {
           
            return null;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan expiration) where T : class
    {
        var json = JsonSerializer.Serialize(value);
        await _cache.SetStringAsync(key, json, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiration
        });
    }

    public async Task RemoveAsync(string key)
    {
        await _cache.RemoveAsync(key);
    }
}