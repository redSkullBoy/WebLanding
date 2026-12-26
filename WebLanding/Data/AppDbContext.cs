using Microsoft.EntityFrameworkCore;
using WebLanding.Models;

namespace WebLanding.Data;

/// <summary>
/// Контекст базы данных приложения (поддерживает SQLite и PostgreSQL).
/// </summary>
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<SiteSettings> SiteSettings => Set<SiteSettings>();
    public DbSet<StatItem> StatItems => Set<StatItem>();
    public DbSet<ServiceItem> Services => Set<ServiceItem>();
    public DbSet<GalleryPhoto> GalleryPhotos => Set<GalleryPhoto>();
    public DbSet<AdvantageItem> Advantages => Set<AdvantageItem>();
    public DbSet<FaqItem> Faqs => Set<FaqItem>();
    public DbSet<ReviewItem> Reviews => Set<ReviewItem>();
    public DbSet<LeadRequest> LeadRequests => Set<LeadRequest>();
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<SocialLink> SocialLinks => Set<SocialLink>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AdminUser>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<LeadRequest>()
            .Property(l => l.Status)
            .HasConversion<int>();

        modelBuilder.Entity<LeadRequest>()
            .HasIndex(l => l.CreatedAtUtc);

        modelBuilder.Entity<LeadRequest>()
            .HasIndex(l => l.Status);

        modelBuilder.Entity<LeadRequest>()
            .HasIndex(l => l.NotificationProcessedAtUtc);

        // Singleton SiteSettings: допустима только строка с Id = 1.
        modelBuilder.Entity<SiteSettings>()
            .ToTable(t => t.HasCheckConstraint("CK_SiteSettings_Singleton", "\"Id\" = 1"));

        // Не более одной Приоритетной услуги (IsFeatured = true).
        var featuredServiceFilter = Database.IsNpgsql()
            ? "\"IsFeatured\" = TRUE"
            : "\"IsFeatured\" = 1";

        modelBuilder.Entity<ServiceItem>()
            .HasIndex(s => s.IsFeatured)
            .HasDatabaseName("IX_Services_IsFeatured_True")
            .IsUnique()
            .HasFilter(featuredServiceFilter);
    }
}
