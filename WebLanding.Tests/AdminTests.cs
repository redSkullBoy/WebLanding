using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WebLanding.Data;
using WebLanding.Tests.Infrastructure;
using Xunit;

namespace WebLanding.Tests;

public class AdminTests
{
    [Fact]
    public async Task AdminSettings_StoresEncryptedToken_AndDoesNotExposeItInHtml()
    {
        using var factory = new IntegrationTestFactory();
        using var client = TestHelpers.CreateClient(factory);
        await TestHelpers.LoginAsync(client);

        const string plainToken = "123456789:TEST_SECRET_TOKEN";
        var token = await TestHelpers.GetAntiForgeryTokenAsync(client, "/AdminSettings");
        var save = await client.PostAsync(
            "/AdminSettings",
            new FormUrlEncodedContent(new Dictionary<string, string?>
            {
                ["TelegramEnabled"] = "true",
                ["TelegramBotToken"] = plainToken,
                ["TelegramChatId"] = "-100123",
                ["VkEnabled"] = "false",
                ["VkBotToken"] = "",
                ["VkChatId"] = "",
                ["__RequestVerificationToken"] = token
            }));

        Assert.Equal(HttpStatusCode.Redirect, save.StatusCode);
        Assert.Equal("/AdminSettings", save.Headers.Location?.ToString());

        var page = await client.GetAsync("/AdminSettings");
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        var rawHtml = await page.Content.ReadAsStringAsync();
        Assert.DoesNotContain(plainToken, rawHtml);
        Assert.DoesNotContain("dp:v1:", rawHtml);
        Assert.Contains("Токен сохранён в зашифрованном виде", WebUtility.HtmlDecode(rawHtml));

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var settings = await db.SiteSettings.AsNoTracking().SingleAsync();
        Assert.StartsWith("dp:v1:", settings.TelegramBotToken);
        Assert.DoesNotContain(plainToken, settings.TelegramBotToken);
    }

    [Fact]
    public async Task SaveService_SwitchingFeatured_LeavesExactlyOneFeaturedService()
    {
        using var factory = new IntegrationTestFactory();
        using var client = TestHelpers.CreateClient(factory);
        await TestHelpers.LoginAsync(client);

        var token = await TestHelpers.GetAntiForgeryTokenAsync(client, "/AdminContent/Services");
        var save = await client.PostAsync(
            "/AdminContent/SaveService",
            new FormUrlEncodedContent(new Dictionary<string, string?>
            {
                ["Id"] = "2",
                ["Title"] = "Тестовая услуга",
                ["Description"] = "Описание тестовой услуги",
                ["SortOrder"] = "2",
                ["IsFeatured"] = "true",
                ["__RequestVerificationToken"] = token
            }));

        Assert.Equal(HttpStatusCode.Redirect, save.StatusCode);
        Assert.Equal("/AdminContent/Services", save.Headers.Location?.ToString());

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var featured = await db.Services.Where(s => s.IsFeatured).ToListAsync();
        var single = Assert.Single(featured);
        Assert.Equal(2, single.Id);
    }
}
