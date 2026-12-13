using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using WebLanding.Data;
using WebLanding.Services;

internal class Program
{
    private static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews();
        builder.Services.AddMemoryCache();
        builder.Services.AddSingleton<ILandingCacheService, LandingCacheService>();
        builder.Services.AddSingleton<NotificationBackgroundQueue>();
        builder.Services.AddHostedService<NotificationBackgroundService>();
        builder.Services.AddScoped<IImageStorageService, ImageStorageService>();
        builder.Services.AddHttpClient("TelegramBot", c => c.Timeout = TimeSpan.FromSeconds(10));
        builder.Services.AddHttpClient("VkBot", c => c.Timeout = TimeSpan.FromSeconds(10));
        builder.Services.AddScoped<ITelegramNotificationService, TelegramNotificationService>();
        builder.Services.AddScoped<IVkNotificationService, VkNotificationService>();
        builder.Services.AddScoped<INotificationService, NotificationService>();
        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.LogoutPath = "/Account/Logout";
                options.AccessDeniedPath = "/Account/Login";
                options.ExpireTimeSpan = TimeSpan.FromDays(7);
                options.SlidingExpiration = true;
            });

        builder.Services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = async (context, token) =>
            {
                context.HttpContext.Response.ContentType = "application/json; charset=utf-8";
                await context.HttpContext.Response.WriteAsJsonAsync(
                    new { success = false, message = "Слишком много запросов. Пожалуйста, попробуйте через минуту." },
                    token);
            };

            options.AddPolicy("booking", httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 1,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0
                    }));

            options.AddPolicy("login", httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 5,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0
                    }));
        });

        var databaseProvider = builder.Configuration["DatabaseProvider"] ?? "Sqlite";
        builder.Services.AddDbContext<AppDbContext>(options =>
        {
            if (string.Equals(databaseProvider, "PostgreSQL", StringComparison.OrdinalIgnoreCase))
            {
                var pgConnection = builder.Configuration.GetConnectionString("PostgreSQL")
                    ?? throw new InvalidOperationException("Строка подключения 'PostgreSQL' не задана.");
                options.UseNpgsql(pgConnection);
            }
            else
            {
                var sqliteConnection = builder.Configuration.GetConnectionString("Sqlite")
                    ?? "Data Source=weblanding.db";
                options.UseSqlite(sqliteConnection);
            }
        });

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            await DbInitializer.InitializeAsync(scope.ServiceProvider);
        }

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseRateLimiter();

        app.UseAuthentication();
        app.UseAuthorization();

        // MapStaticAssets отдаёт только файлы, известные на этапе сборки, поэтому
        // загруженные через админку фото (wwwroot/uploads) отдаём через UseStaticFiles.
        app.UseStaticFiles();
        app.MapStaticAssets();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        await app.RunAsync();
    }
}
