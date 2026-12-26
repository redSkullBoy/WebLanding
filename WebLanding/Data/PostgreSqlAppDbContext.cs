using Microsoft.EntityFrameworkCore;

namespace WebLanding.Data;

/// <summary>
/// Контекст для PostgreSQL: использует отдельный набор EF-миграций (Migrations/PostgreSql),
/// при этом модель и логика наследуются от <see cref="AppDbContext"/>.
/// </summary>
public class PostgreSqlAppDbContext(DbContextOptions<PostgreSqlAppDbContext> options) : AppDbContext(options);
