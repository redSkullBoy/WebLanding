using System.Net;
using WebLanding.Tests.Infrastructure;
using Xunit;

namespace WebLanding.Tests;

public class PublicCaptionsTests
{
    [Fact]
    public async Task AdminContent_SaveCaptions_RendersCustomLabelsAndDeveloperCredit()
    {
        using var factory = new IntegrationTestFactory();
        using var client = TestHelpers.CreateClient(factory);
        await TestHelpers.LoginAsync(client);

        var token = await TestHelpers.GetAntiForgeryTokenAsync(client, "/AdminContent/Contacts");
        var save = await client.PostAsync(
            "/AdminContent/SaveCaptions",
            new FormUrlEncodedContent(new Dictionary<string, string?>
            {
                ["ContactAddressLabel"] = "ЛОКАЦИЯ",
                ["ContactWorkingHoursLabel"] = "ЧАСЫ РАБОТЫ",
                ["ContactCommunicationLabel"] = "КОНТАКТ",
                ["PrivacyLinkText"] = "Наша политика",
                ["DeveloperCreditText"] = "Сделал Иван",
                ["DeveloperCreditUrl"] = "https://example.test/credit",
                ["__RequestVerificationToken"] = token
            }));

        Assert.Equal(HttpStatusCode.Redirect, save.StatusCode);
        Assert.Equal("/AdminContent/Contacts", save.Headers.Location?.ToString());

        var page = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        var html = WebUtility.HtmlDecode(await page.Content.ReadAsStringAsync());

        Assert.Contains("ЛОКАЦИЯ", html);
        Assert.Contains("ЧАСЫ РАБОТЫ", html);
        Assert.Contains("КОНТАКТ", html);
        Assert.Contains("Наша политика", html);
        Assert.Contains("Сделал Иван", html);
        Assert.Contains("href=\"https://example.test/credit\"", html);
        Assert.DoesNotContain("Сайт сделал Дмитрий Техник", html);
        Assert.DoesNotContain("vk.ru/domitoritexnik", html);
    }
}
