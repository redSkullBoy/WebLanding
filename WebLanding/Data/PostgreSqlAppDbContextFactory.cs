using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WebLanding.Data;

/// <summary>
/// Фабрика для design-time команд EF CLI (dotnet ef migrations add --context PostgreSqlAppDbContext),
/// чтобы генерация миграций PostgreSQL не зависела от выбранного в appsettings провайдера.
/// </summary>
public sealed class PostgreSqlAppDbContextFactory : IDesignTimeDbContextFactory<PostgreSqlAppDbContext>
{
    public PostgreSqlAppDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__PostgreSQL")
            ?? "Host=localhost;Port=5432;Database=weblanding;Username=postgres;Password=postgres";
        var options = new DbContextOptionsBuilder<PostgreSqlAppDbContext>()
            .UseNpgsql(connectionString)
            .Options;
        return new PostgreSqlAppDbContext(options);
    }
}
