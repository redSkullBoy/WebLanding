using System.Net;
using WebLanding.Tests.Infrastructure;
using Xunit;

namespace WebLanding.Tests;

public class PrivacyPolicyTests
{
    [Fact]
    public async Task DefaultPrivacyPolicy_RendersInView()
    {
        using var factory = new IntegrationTestFactory();
        using var client = TestHelpers.CreateClient(factory);

        var response = await client.GetAsync("/Home/Privacy");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
        Assert.Contains("Политика конфиденциальности", html);
        Assert.Contains("1. Какие данные мы собираем", html);
        Assert.Contains("АВГ СЕРВИС", html);
        Assert.DoesNotContain("{{", html);
    }

    [Fact]
    public async Task AdminContent_SavePrivacyPolicy_RendersEditedPolicyWithTokens()
    {
        using var factory = new IntegrationTestFactory();
        using var client = TestHelpers.CreateClient(factory);
        await TestHelpers.LoginAsync(client);

        const string title = "Наша политика";
        const string template = "<p>Бренд: {{brand}}</p><p>Поле: {{extra_field_label}}</p>{{contacts}}";

        var token = await TestHelpers.GetAntiForgeryTokenAsync(client, "/AdminContent/Contacts");
        var save = await client.PostAsync(
            "/AdminContent/SavePrivacyPolicy",
            new FormUrlEncodedContent(new Dictionary<string, string?>
            {
                ["PrivacyPolicyTitle"] = title,
                ["PrivacyPolicyHtml"] = template,
                ["__RequestVerificationToken"] = token
            }));

        Assert.Equal(HttpStatusCode.Redirect, save.StatusCode);
        Assert.Equal("/AdminContent/Contacts", save.Headers.Location?.ToString());

        var page = await client.GetAsync("/Home/Privacy");
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        var html = WebUtility.HtmlDecode(await page.Content.ReadAsStringAsync());
        Assert.Contains(title, html);
        Assert.Contains("Бренд: АВГ СЕРВИС", html);
        Assert.Contains("Поле: Марка и модель", html);
        Assert.Contains("Казань, ул. Родины, 4, корп. 1", html);
        Assert.Contains("+7 (953) 899-49-96", html);
        Assert.DoesNotContain("{{", html);
    }
}
