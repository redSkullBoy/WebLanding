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

public class BookingApiTests
{
    [Fact]
    public async Task ValidBooking_SavesLeadAndReturnsId()
    {
        using var factory = new IntegrationTestFactory();
        using var client = TestHelpers.CreateClient(factory);
        var token = await TestHelpers.GetAntiForgeryTokenAsync(client, "/");

        var response = await client.PostAsync(
            "/api/booking",
            new FormUrlEncodedContent(new Dictionary<string, string?>
            {
                ["Name"] = "Иван Тестов",
                ["Phone"] = "+7 (900) 123-45-67",
                ["Service"] = "Комплексное ТО",
                ["ExtraInfo"] = "Volkswagen Polo",
                ["Comment"] = "Тестовая заявка",
                ["Consent"] = "true",
                ["Website"] = "",
                ["__RequestVerificationToken"] = token
            }));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(json.RootElement.GetProperty("success").GetBoolean());
        var leadId = json.RootElement.GetProperty("id").GetInt32();
        Assert.True(leadId > 0);

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var lead = await db.LeadRequests.SingleAsync(l => l.Id == leadId);
        Assert.Equal("Иван Тестов", lead.Name);
        Assert.Equal("+7 (900) 123-45-67", lead.Phone);
        Assert.Equal("Комплексное ТО", lead.Service);
        Assert.Equal("Volkswagen Polo", lead.ExtraInfo);
        Assert.Equal(LeadStatus.New, lead.Status);
    }

    [Fact]
    public async Task InvalidBooking_ReturnsBadRequestAndDoesNotSaveLead()
    {
        using var factory = new IntegrationTestFactory();
        using var client = TestHelpers.CreateClient(factory);
        var token = await TestHelpers.GetAntiForgeryTokenAsync(client, "/");

        var response = await client.PostAsync(
            "/api/booking",
            new FormUrlEncodedContent(new Dictionary<string, string?>
            {
                ["Name"] = "",
                ["Phone"] = "123",
                ["Consent"] = "false",
                ["Website"] = "",
                ["__RequestVerificationToken"] = token
            }));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.False(json.RootElement.GetProperty("success").GetBoolean());
        Assert.False(string.IsNullOrWhiteSpace(json.RootElement.GetProperty("message").GetString()));

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(0, await db.LeadRequests.CountAsync());
    }

    [Fact]
    public async Task BookingWithFilledHoneypot_ReturnsSuccessWithoutSavingLead()
    {
        using var factory = new IntegrationTestFactory();
        using var client = TestHelpers.CreateClient(factory);
        var token = await TestHelpers.GetAntiForgeryTokenAsync(client, "/");

        var response = await client.PostAsync(
            "/api/booking",
            new FormUrlEncodedContent(new Dictionary<string, string?>
            {
                ["Name"] = "Спам-бот",
                ["Phone"] = "+7 (900) 000-00-00",
                ["Consent"] = "true",
                ["Website"] = "http://spam.example",
                ["__RequestVerificationToken"] = token
            }));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(json.GetProperty("success").GetBoolean());
        Assert.Equal(0, json.GetProperty("id").GetInt32());

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(0, await db.LeadRequests.CountAsync());
    }
}
