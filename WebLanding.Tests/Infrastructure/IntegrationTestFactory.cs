using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace WebLanding.Tests.Infrastructure;

/// <summary>
/// Поднимает приложение в памяти с изолированной временной SQLite-БД и отдельным
/// каталогом ключей Data Protection; после теста удаляет временные файлы.
/// </summary>
public sealed class IntegrationTestFactory : WebApplicationFactory<Program>
{
    public const string AdminPassword = "TestAdmin123!";

    private readonly string _tempDir;

    public IntegrationTestFactory()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "weblanding-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
        DbPath = Path.Combine(_tempDir, "test.db");
        KeysPath = Path.Combine(_tempDir, "keys");
    }

    public string DbPath { get; }

    public string KeysPath { get; }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("DatabaseProvider", "Sqlite");
        builder.UseSetting("ConnectionStrings:Sqlite", $"Data Source={DbPath}");
        builder.UseSetting("AdminDefaults:Username", "admin");
        builder.UseSetting("AdminDefaults:Password", AdminPassword);
        builder.UseSetting("DataProtection:KeysPath", KeysPath);

        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DatabaseProvider"] = "Sqlite",
                ["ConnectionStrings:Sqlite"] = $"Data Source={DbPath}",
                ["AdminDefaults:Username"] = "admin",
                ["AdminDefaults:Password"] = AdminPassword,
                ["DataProtection:KeysPath"] = KeysPath,
                ["Logging:LogLevel:Default"] = "Error",
                ["Logging:LogLevel:Microsoft"] = "Error"
            });
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        try
        {
            if (Directory.Exists(_tempDir))
                Directory.Delete(_tempDir, recursive: true);
        }
        catch
        {
            // Временная папка теста не должна ронять прогон при блокировке файла.
        }
    }
}
