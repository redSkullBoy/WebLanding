using System.Net;
using WebLanding.Tests.Infrastructure;
using Xunit;

namespace WebLanding.Tests;

public class AuthTests
{
    [Fact]
    public async Task AdminPage_WithoutAuth_RedirectsToLogin()
    {
        using var factory = new IntegrationTestFactory();
        using var client = TestHelpers.CreateClient(factory);

        var response = await client.GetAsync("/AdminLeads");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/Login", response.Headers.Location?.ToString());
    }

    [Fact]
    public async Task Login_ValidCredentials_AllowsAdminAccess_AndLogoutRevokesSession()
    {
        using var factory = new IntegrationTestFactory();
        using var client = TestHelpers.CreateClient(factory);

        await TestHelpers.LoginAsync(client);

        var leads = await client.GetAsync("/AdminLeads");
        Assert.Equal(HttpStatusCode.OK, leads.StatusCode);

        var token = TestHelpers.ExtractToken(await leads.Content.ReadAsStringAsync());
        var logout = await client.PostAsync(
            "/Account/Logout",
            new FormUrlEncodedContent(new Dictionary<string, string?>
            {
                ["__RequestVerificationToken"] = token
            }));

        Assert.Equal(HttpStatusCode.Redirect, logout.StatusCode);
        Assert.Equal("/Account/Login", logout.Headers.Location?.ToString());

        var afterLogout = await client.GetAsync("/AdminLeads");
        Assert.Equal(HttpStatusCode.Redirect, afterLogout.StatusCode);
        Assert.Contains("/Account/Login", afterLogout.Headers.Location?.ToString());
    }

    [Fact]
    public async Task Login_WrongPassword_ShowsErrorAndDoesNotAuthenticate()
    {
        using var factory = new IntegrationTestFactory();
        using var client = TestHelpers.CreateClient(factory);
        var token = await TestHelpers.GetAntiForgeryTokenAsync(client, "/Account/Login");

        var response = await client.PostAsync(
            "/Account/Login",
            new FormUrlEncodedContent(new Dictionary<string, string?>
            {
                ["Username"] = "admin",
                ["Password"] = "WrongPassword123!",
                ["RememberMe"] = "false",
                ["ReturnUrl"] = "",
                ["__RequestVerificationToken"] = token
            }));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("Неверный логин или пароль.", WebUtility.HtmlDecode(html));

        var admin = await client.GetAsync("/AdminLeads");
        Assert.Equal(HttpStatusCode.Redirect, admin.StatusCode);
        Assert.Contains("/Account/Login", admin.Headers.Location?.ToString());
    }
}
