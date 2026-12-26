using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using WebLanding.Data;
using WebLanding.Services;

public partial class Program
{
    private static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews();
        builder.Services.AddMemoryCache();
        builder.Services.AddSingleton<IAppTimeService, AppTimeService>();
        builder.Services.AddSingleton<ILandingCacheService, LandingCacheService>();
        builder.Services.AddSingleton<NotificationBackgroundQueue>();
        builder.Services.AddHostedService<NotificationBackgroundService>();
        builder.Services.AddScoped<IImageStorageService, ImageStorageService>();
        builder.Services.AddHttpClient("TelegramBot", c => c.Timeout = TimeSpan.FromSeconds(10))
            .RemoveAllLoggers();
        builder.Services.AddHttpClient("VkBot", c => c.Timeout = TimeSpan.FromSeconds(10));
        builder.Services.AddScoped<ITelegramNotificationService, TelegramNotificationService>();
        builder.Services.AddScoped<IVkNotificationService, VkNotificationService>();
        builder.Services.AddScoped<INotificationService, NotificationService>();

        var dataProtectionBuilder = builder.Services.AddDataProtection()
            .SetApplicationName("WebLanding");
        var dataProtectionKeysPath = builder.Configuration["DataProtection:KeysPath"];
        if (!string.IsNullOrWhiteSpace(dataProtectionKeysPath))
        {
            var resolvedKeysPath = Path.IsPathRooted(dataProtectionKeysPath)
                ? dataProtectionKeysPath
                : Path.Combine(builder.Environment.ContentRootPath, dataProtectionKeysPath);
            Directory.CreateDirectory(resolvedKeysPath);
            dataProtectionBuilder.PersistKeysToFileSystem(new DirectoryInfo(resolvedKeysPath));
        }
        builder.Services.AddSingleton<ITokenProtector, TokenProtector>();

        builder.Services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            options.KnownIPNetworks.Clear();
            options.KnownProxies.Clear();
        });

        var isDevelopment = builder.Environment.IsDevelopment();

        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.LogoutPath = "/Account/Logout";
                options.AccessDeniedPath = "/Account/Login";
                options.ExpireTimeSpan = TimeSpan.FromDays(7);
                options.SlidingExpiration = true;
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.SecurePolicy = isDevelopment
                    ? CookieSecurePolicy.SameAsRequest
                    : CookieSecurePolicy.Always;
                options.Events = new CookieAuthenticationEvents
                {
                    OnValidatePrincipal = async context =>
                    {
                        var userIdRaw = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                        var stamp = context.Principal?.FindFirstValue("SecurityStamp");
                        if (!int.TryParse(userIdRaw, out var userId) || string.IsNullOrWhiteSpace(stamp))
                        {
                            context.RejectPrincipal();
                            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                            return;
                        }

                        var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
                        var currentStamp = await db.AdminUsers.AsNoTracking()
                            .Where(u => u.Id == userId)
                            .Select(u => u.SecurityStamp)
                            .FirstOrDefaultAsync();

                        if (!string.Equals(currentStamp, stamp, StringComparison.Ordinal))
                        {
                            context.RejectPrincipal();
                            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                        }
                    }
                };
            });

        builder.Services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = async (context, token) =>
            {
                var path = context.HttpContext.Request.Path;
                if (path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase))
                {
                    context.HttpContext.Response.ContentType = "application/json; charset=utf-8";
                    await context.HttpContext.Response.WriteAsJsonAsync(
                        new { success = false, message = "Слишком много запросов. Пожалуйста, попробуйте через минуту." },
                        token);
                    return;
                }

                if (path.StartsWithSegments("/Account/Login", StringComparison.OrdinalIgnoreCase))
                {
                    context.HttpContext.Response.Redirect("/Account/Login?rateLimited=1");
                    return;
                }

                context.HttpContext.Response.ContentType = "text/plain; charset=utf-8";
                await context.HttpContext.Response.WriteAsync("Слишком много запросов. Попробуйте через минуту.", token);
            };

            options.AddPolicy("booking", httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 3,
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
        if (string.Equals(databaseProvider, "PostgreSQL", StringComparison.OrdinalIgnoreCase))
        {
            var pgConnection = builder.Configuration.GetConnectionString("PostgreSQL")
                ?? throw new InvalidOperationException("Строка подключения 'PostgreSQL' не задана.");
            builder.Services.AddDbContext<PostgreSqlAppDbContext>(options => options.UseNpgsql(pgConnection));
            builder.Services.AddScoped<AppDbContext>(sp => sp.GetRequiredService<PostgreSqlAppDbContext>());
        }
        else
        {
            var sqliteConnection = builder.Configuration.GetConnectionString("Sqlite")
                ?? "Data Source=weblanding.db";
            builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(sqliteConnection));
        }

        var app = builder.Build();

        app.UseForwardedHeaders();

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

        // Показываем русскую страницу ошибки для 404 и других ответов без тела.
        app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}");

        app.UseHttpsRedirection();

        app.Use(async (context, next) =>
        {
            context.Response.Headers["X-Content-Type-Options"] = "nosniff";
            context.Response.Headers["X-Frame-Options"] = "DENY";
            context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
            context.Response.Headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
            await next();
        });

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
