using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ServiceAdvice.Api.Contracts;

namespace ServiceAdvice.IntegrationTests;

public sealed class ApiTests : IClassFixture<ApiFactory>, IDisposable
{
    private readonly ApiFactory _factory;
    private readonly HttpClient _client;

    public ApiTests(ApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        factory.Seed();
    }

    [Fact]
    public async Task Login_WithCorrectPassword_ReturnsJwtAndRole()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest("analytiker@test.se", "Demo123!"));
        var body = await response.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(body!.Token));
        Assert.Equal("Analytiker", body.User.Role);
    }

    [Fact]
    public async Task Login_WithWrongPassword_Returns401()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest("analytiker@test.se", "Fel12345!"));
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ProtectedEndpoint_WithoutToken_Returns401()
    {
        var response = await _client.GetAsync("/api/service-advices");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Analyst_CanCreateAdvice()
    {
        await LoginAs("analytiker@test.se");
        var request = new CreateAdviceRequest(1, "Justering", "Låg", "Justera tomgångsvarvet på motorn.");
        var response = await _client.PostAsJsonAsync("/api/service-advices", request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var advice = await response.Content.ReadFromJsonAsync<AdviceResponse>();
        Assert.Equal(DateOnly.FromDateTime(DateTime.Today.AddDays(30)), advice!.DueDate);
    }

    [Fact]
    public async Task Analyst_CanRecallNewUnassignedAdvice()
    {
        await LoginAs("analytiker@test.se");
        var create = await _client.PostAsJsonAsync("/api/service-advices",
            new CreateAdviceRequest(1, "Kontroll", "Medel", "Kontrollera ett nytt mätvärde."));
        var advice = await create.Content.ReadFromJsonAsync<AdviceResponse>();
        var response = await _client.PutAsync($"/api/service-advices/{advice!.Id}/recall", null);
        var recalled = await response.Content.ReadFromJsonAsync<AdviceResponse>();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Återkallat", recalled!.Status);
    }

    [Fact]
    public async Task Manager_OnlyReceivesOwnDealersData()
    {
        await LoginAs("chef@test.se");
        var advice = await _client.GetFromJsonAsync<List<AdviceResponse>>("/api/service-advices");
        Assert.Single(advice!);
        Assert.All(advice!, x => Assert.Equal(1, x.DealerId));
    }

    [Fact]
    public async Task Manager_CannotAssignAdviceFromAnotherDealer()
    {
        await LoginAs("chef@test.se");
        var response = await _client.PutAsJsonAsync("/api/service-advices/2/assign", new AssignRequest(3));
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Technician_CannotReportAnotherTechniciansAdvice()
    {
        await LoginAs("tekniker@test.se");
        var request = new FeedbackRequest("Inget fel hittat", "Kontrollerade hela motorn.", 30);
        var response = await _client.PostAsJsonAsync("/api/service-advices/2/feedback", request);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task InvalidCreateRequest_Returns400()
    {
        await LoginAs("analytiker@test.se");
        var request = new CreateAdviceRequest(1, "Kontroll", "Hög", "kort");
        var response = await _client.PostAsJsonAsync("/api/service-advices", request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task LoginAs(string email)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, "Demo123!"));
        var login = await response.Content.ReadFromJsonAsync<LoginResponse>();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.Token);
    }

    public void Dispose() => _client.Dispose();
}
