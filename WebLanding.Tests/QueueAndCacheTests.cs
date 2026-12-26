using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WebLanding.Data;
using WebLanding.Models;
using WebLanding.Tests.Infrastructure;
using Xunit;

namespace WebLanding.Tests;

public class QueueAndCacheTests
{
    [Fact]
    public async Task PendingNotification_InDatabase_IsProcessedByBackgroundService()
    {
        using var factory = new IntegrationTestFactory();
        using var client = TestHelpers.CreateClient(factory);

        int leadId;
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var lead = new LeadRequest
            {
                Name = "Фоновая заявка",
                Phone = "+7 (900) 111-22-33",
                Status = LeadStatus.New,
                CreatedAtUtc = DateTime.UtcNow
            };
            db.LeadRequests.Add(lead);
            await db.SaveChangesAsync();
            leadId = lead.Id;
        }

        LeadRequest? processed = null;
        var deadline = DateTime.UtcNow.AddSeconds(8);
        while (DateTime.UtcNow < deadline)
        {
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var row = await db.LeadRequests.AsNoTracking().SingleAsync(l => l.Id == leadId);
            if (row.NotificationProcessedAtUtc is not null)
            {
                processed = row;
                break;
            }

            await Task.Delay(200);
        }

        Assert.NotNull(processed);
        Assert.Equal(1, processed!.NotificationAttempts);
        Assert.Null(processed.NotificationLockedUntilUtc);
        Assert.NotNull(processed.NotificationProcessedAtUtc);
    }

    [Fact]
    public async Task LandingCache_DetectsCacheVersionChangeInDatabase()
    {
        using var factory = new IntegrationTestFactory();
        using var client = TestHelpers.CreateClient(factory);

        var firstPage = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, firstPage.StatusCode);
        Assert.DoesNotContain("CROSSINSTANCE_MARKER", await firstPage.Content.ReadAsStringAsync());

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.Database.ExecuteSqlRawAsync("""
                UPDATE "SiteSettings"
                SET "BrandName" = 'CROSSINSTANCE_MARKER',
                    "CacheVersion" = "CacheVersion" + 1;
                """);
        }

        var secondPage = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, secondPage.StatusCode);
        var html = WebUtility.HtmlDecode(await secondPage.Content.ReadAsStringAsync());
        Assert.Contains("CROSSINSTANCE_MARKER", html);
    }

    [Fact]
    public async Task AdminSettingsPost_IncrementsLandingCacheVersion()
    {
        using var factory = new IntegrationTestFactory();
        using var client = TestHelpers.CreateClient(factory);
        await TestHelpers.LoginAsync(client);

        long before;
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            before = await db.SiteSettings.AsNoTracking().Select(s => s.CacheVersion).SingleAsync();
        }

        var token = await TestHelpers.GetAntiForgeryTokenAsync(client, "/AdminSettings");
        var save = await client.PostAsync(
            "/AdminSettings",
            new FormUrlEncodedContent(new Dictionary<string, string?>
            {
                ["TelegramEnabled"] = "false",
                ["TelegramBotToken"] = "",
                ["TelegramChatId"] = "",
                ["VkEnabled"] = "false",
                ["VkBotToken"] = "",
                ["VkChatId"] = "",
                ["__RequestVerificationToken"] = token
            }));

        Assert.Equal(HttpStatusCode.Redirect, save.StatusCode);
        Assert.Equal("/AdminSettings", save.Headers.Location?.ToString());

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var after = await db.SiteSettings.AsNoTracking().Select(s => s.CacheVersion).SingleAsync();
            Assert.Equal(before + 1, after);
        }
    }

    [Fact]
    public async Task BookingApi_ValidBooking_IsMarkedProcessedInDatabase()
    {
        using var factory = new IntegrationTestFactory();
        using var client = TestHelpers.CreateClient(factory);
        var token = await TestHelpers.GetAntiForgeryTokenAsync(client, "/");

        var response = await client.PostAsync(
            "/api/booking",
            new FormUrlEncodedContent(new Dictionary<string, string?>
            {
                ["Name"] = "Очередь в БД",
                ["Phone"] = "+7 (900) 222-33-44",
                ["Consent"] = "true",
                ["Website"] = "",
                ["__RequestVerificationToken"] = token
            }));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var leadId = json.GetProperty("id").GetInt32();

        var deadline = DateTime.UtcNow.AddSeconds(8);
        bool processed = false;
        while (DateTime.UtcNow < deadline)
        {
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            processed = await db.LeadRequests.AsNoTracking()
                .AnyAsync(l => l.Id == leadId && l.NotificationProcessedAtUtc != null);
            if (processed)
                break;

            await Task.Delay(200);
        }

        Assert.True(processed);
    }
}
