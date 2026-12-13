using Microsoft.EntityFrameworkCore;
using WebLanding.Data;

namespace WebLanding.Services;

public record UploadsStats(int Count, double SizeMb);

public record UploadsCleanupResult(int DeletedCount, double FreedMb, bool DirectoryExists);

/// <summary>
/// Сервис валидации, сохранения и очистки загруженных изображений в wwwroot/uploads.
/// </summary>
public interface IImageStorageService
{
    Task<string?> ValidateImageAsync(IFormFile? file);
    Task<string?> SaveUploadedImageAsync(IFormFile? file);
    UploadsStats GetUploadsStats();
    Task<UploadsCleanupResult> CleanupUnusedUploadsAsync();
}

public class ImageStorageService(AppDbContext db, IWebHostEnvironment env) : IImageStorageService
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp", ".gif"
    };

    private string UploadsDir => Path.Combine(env.WebRootPath, "uploads");

    public async Task<string?> ValidateImageAsync(IFormFile? file)
    {
        if (file is null || file.Length == 0)
            return "Сначала выберите файл.";
        if (file.Length > 10 * 1024 * 1024)
            return "Файл слишком большой (максимум 10 МБ).";

        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
            return "Допустимы только JPG, PNG, WEBP и GIF.";

        if (!await HasValidImageSignatureAsync(file))
            return "Файл не является корректным изображением (поддерживаются JPG, PNG, WEBP, GIF).";

        return null;
    }

    public async Task<string?> SaveUploadedImageAsync(IFormFile? file)
    {
        if (await ValidateImageAsync(file) is not null || file is null)
            return null;

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        Directory.CreateDirectory(UploadsDir);

        var fileName = $"{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(UploadsDir, fileName);

        await using var stream = File.Create(fullPath);
        await file.CopyToAsync(stream);

        return $"/uploads/{fileName}";
    }

    public UploadsStats GetUploadsStats()
    {
        if (!Directory.Exists(UploadsDir))
            return new UploadsStats(0, 0.0);

        var files = new DirectoryInfo(UploadsDir).GetFiles();
        var sizeMb = Math.Round(files.Sum(f => f.Length) / (1024.0 * 1024.0), 2);
        return new UploadsStats(files.Length, sizeMb);
    }

    public async Task<UploadsCleanupResult> CleanupUnusedUploadsAsync()
    {
        if (!Directory.Exists(UploadsDir))
            return new UploadsCleanupResult(0, 0.0, false);

        var usedFileNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var settings = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync();
        if (settings is not null)
        {
            AddIfUploadPath(usedFileNames, settings.HeroImagePath);
            AddIfUploadPath(usedFileNames, settings.AboutMainImagePath);
            AddIfUploadPath(usedFileNames, settings.AboutSmallImagePath);
        }

        foreach (var path in await db.Services.AsNoTracking().Where(s => s.ImagePath != null).Select(s => s.ImagePath!).ToListAsync())
            AddIfUploadPath(usedFileNames, path);

        foreach (var path in await db.GalleryPhotos.AsNoTracking().Select(g => g.ImagePath).ToListAsync())
            AddIfUploadPath(usedFileNames, path);

        var deletedCount = 0;
        long freedBytes = 0;
        foreach (var file in new DirectoryInfo(UploadsDir).GetFiles())
        {
            if (usedFileNames.Contains(file.Name))
                continue;

            var size = file.Length;
            file.Delete();
            deletedCount++;
            freedBytes += size;
        }

        return new UploadsCleanupResult(deletedCount, Math.Round(freedBytes / (1024.0 * 1024.0), 2), true);
    }

    private static void AddIfUploadPath(HashSet<string> usedFileNames, string? webPath)
    {
        if (string.IsNullOrWhiteSpace(webPath))
            return;

        const string prefix = "/uploads/";
        if (webPath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            usedFileNames.Add(Path.GetFileName(webPath));
    }

    private static async Task<bool> HasValidImageSignatureAsync(IFormFile file)
    {
        var header = new byte[12];
        await using var stream = file.OpenReadStream();
        var read = await stream.ReadAsync(header.AsMemory(0, header.Length));
        if (read < 4)
            return false;

        // JPEG: FF D8 FF
        if (header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
            return true;

        // PNG: 89 50 4E 47 0D 0A 1A 0A
        if (read >= 8 &&
            header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
            header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A)
            return true;

        // GIF: GIF8
        if (header[0] == 0x47 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x38)
            return true;

        // WEBP: RIFF....WEBP
        if (read >= 12 &&
            header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46 &&
            header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50)
            return true;

        return false;
    }
}
