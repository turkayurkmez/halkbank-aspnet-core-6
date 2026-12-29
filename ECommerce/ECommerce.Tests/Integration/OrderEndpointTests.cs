using System.Net;
using System.Net.Http.Headers;
using FluentAssertions;

namespace ECommerce.Tests.Integration;

[Collection(ApiCollection.Name)]
public class OrderEndpointTests(ApiFactory factory)
{
    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    [Fact]
    public async Task Token_olmadan_401_doner()
    {
        var response = await factory.CreateClient().PostAsync("/api/orders", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Gecersiz_token_ile_401_doner()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "uydurma.token.degeri");

        var response = await client.PostAsync("/api/orders", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task On_sekizinci_yas_gununde_200_doner()
    {
        var client = await factory.CreateCustomerClientAsync(Today.AddYears(-18));

        var response = await client.PostAsync("/api/orders", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task On_sekiz_yasindan_bir_gun_kucuk_403_alir()
    {
        var client = await factory.CreateCustomerClientAsync(Today.AddYears(-18).AddDays(1));

        var response = await client.PostAsync("/api/orders", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
