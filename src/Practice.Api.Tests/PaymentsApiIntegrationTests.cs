using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Practice.Api.Tests;

public class PaymentsApiIntegrationTests : IClassFixture<ApiWebApplicationFactory>
{
    private readonly HttpClient _client;

    public PaymentsApiIntegrationTests(ApiWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_policyholders_returns_json_array()
    {
        var res = await _client.GetAsync("/api/policyholders");
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        await using var stream = await res.Content.ReadAsStreamAsync();
        using var doc = await JsonDocument.ParseAsync(stream);
        Assert.Equal(JsonValueKind.Array, doc.RootElement.ValueKind);
        Assert.True(doc.RootElement.GetArrayLength() > 0);
    }

    [Fact]
    public async Task Get_payments_returns_json_array()
    {
        var res = await _client.GetAsync("/api/payments");
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var list = await res.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(JsonValueKind.Array, list.ValueKind);
    }
}
