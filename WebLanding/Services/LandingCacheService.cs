using Microsoft.Extensions.Caching.Memory;
using WebLanding.ViewModel;

namespace WebLanding.Services;

/// <summary>
/// Кеширует данные главной страницы лендинга и сбрасывает кеш при изменениях в админке.
/// </summary>
public interface ILandingCacheService
{
    Task<LandingPageViewModel> GetOrCreateAsync(Func<Task<LandingPageViewModel>> factory);
    void Invalidate();
}

public class LandingCacheService(IMemoryCache cache) : ILandingCacheService
{
    private const string CacheKey = "LandingPageViewModel";

    public async Task<LandingPageViewModel> GetOrCreateAsync(Func<Task<LandingPageViewModel>> factory)
    {
        if (cache.TryGetValue(CacheKey, out LandingPageViewModel? cached) && cached is not null)
            return cached;

        var model = await factory();
        cache.Set(CacheKey, model, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
        });
        return model;
    }

    public void Invalidate() => cache.Remove(CacheKey);
}
