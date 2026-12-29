using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;

namespace ECommerce.Tests.Integration;

[Collection(ApiCollection.Name)]
public class SystemEndpointTests(ApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Uygulama_gecici_veritabani_ile_ayaga_kalkar()
    {
        var response = await _client.GetAsync("/api/products");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        File.Exists(factory.DatabasePath).Should().BeTrue("testler gerçek ecommerce.db dosyasını kullanmamalı");
    }

    [Fact]
    public async Task Ping_200_doner()
    {
        var body = await _client.GetFromJsonAsync<JsonElement>("/ping");

        body.GetProperty("message").GetString().Should().Be("Uygulama ayakta!");
    }

    // Yeni bir endpoint eklenirse bu test kırılır: onun için de integration testi yazılmalı.
    [Fact]
    public async Task OpenApi_belgesi_test_edilen_endpointlerin_tamamini_listeler()
    {
        var document = await _client.GetFromJsonAsync<JsonElement>("/openapi/v1.json");

        var operations = document.GetProperty("paths").EnumerateObject()
            .SelectMany(path => path.Value.EnumerateObject()
                .Select(operation => $"{operation.Name.ToUpperInvariant()} {path.Name}"));

        operations.Should().BeEquivalentTo(
            "GET /ping",
            "POST /api/Auth/login",
            "POST /api/Auth/register",
            "POST /api/Orders",
            "GET /api/Products",
            "POST /api/Products",
            "GET /api/Products/{id}",
            "PUT /api/Products/{id}",
            "DELETE /api/Products/{id}",
            "GET /api/Products/categories/{categegoryId}",
            "GET /api/Shop",
            "GET /api/Shop/hata");
    }

    [Theory]
    [InlineData("/api/Products", "post", true)]
    [InlineData("/api/Orders", "post", true)]
    [InlineData("/api/Products", "get", false)]
    public async Task OpenApi_belgesi_Bearer_gerektiren_islemleri_isaretler(string path, string method, bool secured)
    {
        var document = await _client.GetFromJsonAsync<JsonElement>("/openapi/v1.json");

        var operation = document.GetProperty("paths").GetProperty(path).GetProperty(method);

        operation.TryGetProperty("security", out _).Should().Be(secured);
    }

    [Fact]
    public async Task Scalar_arayuzu_acilir()
    {
        var response = await _client.GetAsync("/scalar/v1");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.MediaType.Should().Be("text/html");
    }
}
