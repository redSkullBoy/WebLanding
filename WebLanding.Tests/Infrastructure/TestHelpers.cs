using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace WebLanding.Tests.Infrastructure;

internal static partial class TestHelpers
{
    [GeneratedRegex("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"")]
    private static partial Regex TokenRegex();

    public static HttpClient CreateClient(IntegrationTestFactory factory)
    {
        return factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true
        });
    }

    public static async Task<string> GetAntiForgeryTokenAsync(HttpClient client, string url)
    {
        var response = await client.GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        return ExtractToken(html);
    }

    public static string ExtractToken(string html)
    {
        var match = TokenRegex().Match(html);
        Assert.True(match.Success, "Не найден антифоржери-токен в HTML.");
        return match.Groups[1].Value;
    }

    public static async Task LoginAsync(
        HttpClient client,
        string password = IntegrationTestFactory.AdminPassword,
        string username = "admin")
    {
        var token = await GetAntiForgeryTokenAsync(client, "/Account/Login");
        var response = await client.PostAsync(
            "/Account/Login",
            new FormUrlEncodedContent(new Dictionary<string, string?>
            {
                ["Username"] = username,
                ["Password"] = password,
                ["RememberMe"] = "false",
                ["ReturnUrl"] = "",
                ["__RequestVerificationToken"] = token
            }));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/AdminLeads", response.Headers.Location?.ToString());
    }
}
