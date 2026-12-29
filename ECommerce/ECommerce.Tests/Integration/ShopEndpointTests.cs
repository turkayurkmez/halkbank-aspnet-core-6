using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;

namespace ECommerce.Tests.Integration;

[Collection(ApiCollection.Name)]
public class ShopEndpointTests(ApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Info_Development_ayarlarini_doner()
    {
        var body = await _client.GetFromJsonAsync<JsonElement>("/api/shop");

        body.GetProperty("storeName").GetString().Should().Be("ECommerce");
        body.GetProperty("currency").GetString().Should().Be("EUR");
        body.GetProperty("maxOrderItems").GetInt32().Should().Be(15);
    }

    [Fact]
    public async Task Hata_500_ProblemDetails_doner()
    {
        var response = await _client.GetAsync("/api/shop/hata");

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("instance").GetString().Should().Be("/api/shop/hata");
        body.GetProperty("traceId").GetString().Should().NotBeNullOrEmpty();
        body.GetProperty("detail").GetString().Should().Contain("Bu hata bilerek fırlatıldı");
    }
}
