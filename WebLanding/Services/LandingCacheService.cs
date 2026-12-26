using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using WebLanding.Data;
using WebLanding.ViewModel;

namespace WebLanding.Services;

/// <summary>
/// Кеширует данные главной страницы лендинга в IMemoryCache и сбрасывает кеш при изменениях в админке.
/// Версия контента хранится в БД (<see cref="Models.SiteSettings.CacheVersion"/>), поэтому
/// инвалидация видна всем экземплярам приложения, а не только текущему процессу.
/// </summary>
public interface ILandingCacheService
{
    Task<LandingPageViewModel> GetOrCreateAsync(Func<Task<LandingPageViewModel>> factory);
    void Invalidate();
}

public class LandingCacheService(
    IMemoryCache cache,
    IServiceScopeFactory scopeFactory,
    ILogger<LandingCacheService> logger) : ILandingCacheService
{
    private const string CacheKey = "LandingPageViewModel";
    private readonly SemaphoreSlim _lock = new(1, 1);

    private sealed record CachedLanding(long Version, LandingPageViewModel Model);

    public async Task<LandingPageViewModel> GetOrCreateAsync(Func<Task<LandingPageViewModel>> factory)
    {
        var version = await GetVersionAsync();
        if (cache.TryGetValue(CacheKey, out CachedLanding? cached) &&
            cached is not null &&
            cached.Version == version)
        {
            return cached.Model;
        }

        await _lock.WaitAsync();
        try
        {
            version = await GetVersionAsync();
            if (cache.TryGetValue(CacheKey, out cached) &&
                cached is not null &&
                cached.Version == version)
            {
                return cached.Model;
            }

            var model = await factory();
            cache.Set(CacheKey, new CachedLanding(version, model), new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
            });
            return model;
        }
        finally
        {
            _lock.Release();
        }
    }

    public void Invalidate()
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.ExecuteSqlRaw("""UPDATE "SiteSettings" SET "CacheVersion" = "CacheVersion" + 1;""");
        }
        catch (Exception ex)
        {
            // Локальный кэш всё равно сбрасываем; другие экземпляры увидят изменение
            // после истечения TTL или следующего успешного POST.
            logger.LogError(ex, "Не удалось увеличить SiteSettings.CacheVersion при инвалидации кэша лендинга.");
        }

        cache.Remove(CacheKey);
    }

    private async Task<long> GetVersionAsync()
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return await db.SiteSettings.AsNoTracking().Select(s => s.CacheVersion).FirstOrDefaultAsync();
    }
}
