using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using ECommerce.Application.Auth;
using FluentAssertions;

namespace ECommerce.Tests.Integration;

[Collection(ApiCollection.Name)]
public class AuthEndpointTests(ApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    private Task<HttpResponseMessage> Login(string email, string password) =>
        _client.PostAsJsonAsync("/api/auth/login", new { email, password });

    private Task<HttpResponseMessage> Register(string email, DateOnly? birthDate = null) =>
        _client.PostAsJsonAsync("/api/auth/register", new
        {
            email,
            password = ApiFactory.Password,
            fullName = "Test Müşterisi",
            birthDate = birthDate ?? new DateOnly(1990, 1, 1)
        });

    private static async Task<IEnumerable<string>> ErrorFields(HttpResponseMessage response)
    {
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return body.GetProperty("errors").EnumerateObject().Select(e => e.Name).ToList();
    }

    [Fact]
    public async Task Login_dogru_bilgilerle_token_doner()
    {
        var response = await Login("admin@shop.local", ApiFactory.Password);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        auth!.AccessToken.Split('.').Should().HaveCount(3);
        auth.ExpiresAt.Should().BeAfter(DateTime.Now);
    }

    // BİLİNEN SORUN: Handler ArgumentException fırlatıyor, middleware bunu 500'e çeviriyor. Beklenen: 401.
    [Fact]
    public async Task Login_yanlis_parola_ile_500_doner_BilinenSorun()
    {
        var response = await Login("admin@shop.local", "yanlis");

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task Login_bos_alanlarla_400_doner()
    {
        var response = await Login("", "");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await ErrorFields(response)).Should().BeEquivalentTo("Email", "Password");
    }

    [Fact]
    public async Task Login_bozuk_json_ile_400_doner()
    {
        var content = new StringContent("{ bozuk", Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/api/auth/login", content);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Register_201_doner_ve_kullanici_giris_yapabilir()
    {
        var email = ApiFactory.NewEmail();

        var registered = await Register(email);
        var loggedIn = await Login(email, ApiFactory.Password);

        registered.StatusCode.Should().Be(HttpStatusCode.Created);
        loggedIn.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Theory]
    [InlineData("")]
    [InlineData("eposta-degil")]
    public async Task Register_gecersiz_eposta_ile_400_doner(string email)
    {
        var response = await Register(email);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await ErrorFields(response)).Should().BeEquivalentTo("Email");
    }

    [Fact]
    public async Task Register_gelecekteki_dogum_tarihi_ile_400_doner()
    {
        var response = await Register(ApiFactory.NewEmail(), DateOnly.FromDateTime(DateTime.Today).AddDays(1));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await ErrorFields(response)).Should().BeEquivalentTo("BirthDate");
    }

    // BİLİNEN SORUN: Aynı e-posta ikinci kez kaydedilebiliyor. Beklenen: 400 veya 409.
    [Fact]
    public async Task Register_ayni_eposta_ile_tekrar_201_doner_BilinenSorun()
    {
        var email = ApiFactory.NewEmail();
        await Register(email);

        var response = await Register(email);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }
}
