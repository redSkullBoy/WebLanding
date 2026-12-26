using Microsoft.AspNetCore.DataProtection;

namespace WebLanding.Services;

/// <summary>
/// Шифрует и расшифровывает токены ботов Telegram/ВК в <see cref="Models.SiteSettings"/>
/// через ASP.NET Core Data Protection. Зашифрованное значение хранится с префиксом <see cref="Prefix"/>;
/// значения без префикса считаются устаревшим открытым текстом (до миграции) и возвращаются как есть.
/// </summary>
public interface ITokenProtector
{
    bool IsProtected(string? storedValue);
    string Protect(string? plainText);
    string? Unprotect(string? storedValue);
}

public sealed class TokenProtector(
    IDataProtectionProvider dataProtectionProvider,
    ILogger<TokenProtector> logger) : ITokenProtector
{
    public const string Prefix = "dp:v1:";

    private readonly IDataProtector _protector =
        dataProtectionProvider.CreateProtector("WebLanding.SiteSettings.BotTokens.v1");

    public bool IsProtected(string? storedValue) =>
        !string.IsNullOrWhiteSpace(storedValue) &&
        storedValue.StartsWith(Prefix, StringComparison.Ordinal);

    public string Protect(string? plainText)
    {
        if (string.IsNullOrWhiteSpace(plainText))
            return string.Empty;

        return Prefix + _protector.Protect(plainText);
    }

    public string? Unprotect(string? storedValue)
    {
        if (string.IsNullOrWhiteSpace(storedValue))
            return null;

        // Значение без префикса — устаревший открытый токен (мигрируется DbInitializer при старте).
        if (!storedValue.StartsWith(Prefix, StringComparison.Ordinal))
            return storedValue.Trim();

        try
        {
            var payload = storedValue[Prefix.Length..];
            return payload.Length == 0 ? null : _protector.Unprotect(payload);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Не удалось расшифровать токен бота (ключ Data Protection изменён или повреждён).");
            return null;
        }
    }
}
