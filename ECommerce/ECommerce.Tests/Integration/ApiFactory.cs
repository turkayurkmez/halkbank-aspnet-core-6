using System.Net.Http.Headers;
using System.Net.Http.Json;
using ECommerce.Application.Auth;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ECommerce.Tests.Integration;

/// <summary>
/// API'yi bellekte, geçici bir SQLite dosyasıyla ayağa kaldırır.
/// Development ortamı seçildi: migration, seed ve OpenAPI yalnızca bu ortamda çalışıyor.
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    public const string Password = "Pass!123";

    public string DatabasePath { get; } =
        Path.Combine(Path.GetTempPath(), $"ecommerce-test-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        // Pooling=False: testler bitince dosya kilitli kalmasın, silinebilsin.
        builder.UseSetting("ConnectionStrings:Default", $"Data Source={DatabasePath};Pooling=False");
    }

    public static string NewEmail() => $"test-{Guid.NewGuid():N}@shop.local";

    public async Task<HttpClient> CreateAdminClientAsync()
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login",
            new { email = "admin@shop.local", password = Password });
        return await AuthorizeAsync(client, response);
    }

    /// <summary>Yeni bir müşteri kaydeder ve onun token'ını taşıyan istemciyi döner.</summary>
    public async Task<HttpClient> CreateCustomerClientAsync(DateOnly? birthDate = null)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/register", new
        {
            email = NewEmail(),
            password = Password,
            fullName = "Test Müşterisi",
            birthDate = birthDate ?? new DateOnly(1990, 1, 1)
        });
        return await AuthorizeAsync(client, response);
    }

    private static async Task<HttpClient> AuthorizeAsync(HttpClient client, HttpResponseMessage response)
    {
        response.EnsureSuccessStatusCode();
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
        return client;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing && File.Exists(DatabasePath))
        {
            File.Delete(DatabasePath);
        }
    }
}

// Tek host paylaşılır: Program.cs'deki statik Serilog bootstrap logger ikinci kez dondurulamıyor.
[CollectionDefinition(Name)]
public class ApiCollection : ICollectionFixture<ApiFactory>
{
    public const string Name = "Api";
}
