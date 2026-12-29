using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ECommerce.Application.Requests;
using ECommerce.Application.Responses;
using ECommerce.Domain.Entities;
using FluentAssertions;

namespace ECommerce.Tests.Integration;

// Seed kayıtları (ELK-001 vb.) yalnızca okunur; yazan her test kendi ürününü oluşturur.
[Collection(ApiCollection.Name)]
public class ProductEndpointTests(ApiFactory factory)
{
    private const int Missing = 999_999;
    private readonly HttpClient _anonymous = factory.CreateClient();

    private static CreateProductRequest NewRequest() =>
        new("Test Ürünü", $"T-{Guid.NewGuid():N}"[..14].ToUpperInvariant(), 100m, 5, 1);

    private async Task<(CreateProductRequest Request, int Id)> CreateProductAsync()
    {
        var admin = await factory.CreateAdminClientAsync();
        var request = NewRequest();
        var response = await admin.PostAsJsonAsync("/api/products", request);
        response.EnsureSuccessStatusCode();
        var created = await response.Content.ReadFromJsonAsync<CreateProductResponse>();
        return (request, created!.Id);
    }

    private static Product ToProduct(CreateProductRequest r, int id) => new()
    {
        Id = id, Name = r.Name, Sku = r.Sku, Price = r.Price, Stock = r.Stock, CategoryId = r.CategoryId
    };

    [Fact]
    public async Task Liste_seed_urunlerini_icerir()
    {
        var products = await _anonymous.GetFromJsonAsync<List<Product>>("/api/products");

        products!.Select(p => p.Sku).Should().Contain(["ELK-001", "GYM-001", "KTP-001"]);
    }

    [Fact]
    public async Task Id_ile_urun_doner()
    {
        var (request, id) = await CreateProductAsync();

        var product = await _anonymous.GetFromJsonAsync<Product>($"/api/products/{id}");

        product.Should().BeEquivalentTo(ToProduct(request, id));
    }

    [Fact]
    public async Task Olmayan_id_ile_404_ve_mesaj_doner()
    {
        var response = await _anonymous.GetAsync($"/api/products/{Missing}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("message").GetString().Should().Contain(Missing.ToString());
    }

    [Fact]
    public async Task Sayi_olmayan_id_ile_404_doner()
    {
        var response = await _anonymous.GetAsync("/api/products/abc");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Kategoriye_gore_liste_kategori_adini_icerir()
    {
        var products = await _anonymous.GetFromJsonAsync<List<ProductResponseWithCategory>>("/api/products/categories/1");

        products.Should().Contain(p => p.Sku == "ELK-001");
        products.Should().OnlyContain(p => p.CategoryName == "Elektronik");
    }

    [Fact]
    public async Task Olmayan_kategori_bos_liste_doner()
    {
        var products = await _anonymous.GetFromJsonAsync<List<ProductResponseWithCategory>>($"/api/products/categories/{Missing}");

        products.Should().BeEmpty();
    }

    [Fact]
    public async Task Ekleme_token_olmadan_401_doner()
    {
        var response = await _anonymous.PostAsJsonAsync("/api/products", NewRequest());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Ekleme_musteri_token_ile_403_doner()
    {
        var customer = await factory.CreateCustomerClientAsync();

        var response = await customer.PostAsJsonAsync("/api/products", NewRequest());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Ekleme_admin_ile_201_ve_Location_doner()
    {
        var admin = await factory.CreateAdminClientAsync();
        var request = NewRequest();

        var response = await admin.PostAsJsonAsync("/api/products", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<CreateProductResponse>();
        created!.Id.Should().BePositive();
        created.Name.Should().Be(request.Name);
        created.Price.Should().Be(request.Price);
        var fetched = await _anonymous.GetFromJsonAsync<Product>(response.Headers.Location);
        fetched!.Sku.Should().Be(request.Sku);
    }

    [Fact]
    public async Task Ekleme_gecersiz_alanlarla_400_ve_alan_hatalari_doner()
    {
        var admin = await factory.CreateAdminClientAsync();

        var response = await admin.PostAsJsonAsync("/api/products",
            new CreateProductRequest("A", "küçük", 0m, -1, Missing));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("errors").EnumerateObject().Select(e => e.Name)
            .Should().BeEquivalentTo("Name", "Sku", "Price", "Stock", "CategoryId");
    }

    [Fact]
    public async Task Ekleme_kullanilan_SKU_ile_400_doner()
    {
        var admin = await factory.CreateAdminClientAsync();

        var response = await admin.PostAsJsonAsync("/api/products", NewRequest() with { Sku = "ELK-001" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("errors").EnumerateObject().Select(e => e.Name).Should().BeEquivalentTo("Sku");
    }

    // BİLİNEN SORUN: PUT üzerinde [Authorize] yok, anonim kullanıcı ürün güncelleyebiliyor. Beklenen: 401.
    [Fact]
    public async Task Guncelleme_token_olmadan_200_doner_ve_kaydeder_BilinenSorun()
    {
        var (request, id) = await CreateProductAsync();
        var changed = ToProduct(request, id);
        changed.Name = "Güncellendi";

        var response = await _anonymous.PutAsJsonAsync($"/api/products/{id}", changed);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var fetched = await _anonymous.GetFromJsonAsync<Product>($"/api/products/{id}");
        fetched!.Name.Should().Be("Güncellendi");
    }

    [Fact]
    public async Task Guncelleme_farkli_id_ile_400_doner()
    {
        var response = await _anonymous.PutAsJsonAsync("/api/products/1", ToProduct(NewRequest(), 2));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    // BİLİNEN SORUN: Servis null dönüyor, Ok(null) 204 oluyor. Beklenen: 404.
    [Fact]
    public async Task Guncelleme_olmayan_urun_icin_204_doner_BilinenSorun()
    {
        var response = await _anonymous.PutAsJsonAsync($"/api/products/{Missing}", ToProduct(NewRequest(), Missing));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    // BİLİNEN SORUN: PUT doğrulama çalıştırmıyor, negatif fiyat kaydediliyor. Beklenen: 400.
    [Fact]
    public async Task Guncelleme_negatif_fiyati_kabul_eder_BilinenSorun()
    {
        var (request, id) = await CreateProductAsync();
        var changed = ToProduct(request, id);
        changed.Price = -5m;

        var response = await _anonymous.PutAsJsonAsync($"/api/products/{id}", changed);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    // BİLİNEN SORUN: DELETE üzerinde [Authorize] yok, anonim kullanıcı ürün silebiliyor. Beklenen: 401.
    [Fact]
    public async Task Silme_token_olmadan_204_doner_ve_siler_BilinenSorun()
    {
        var (_, id) = await CreateProductAsync();

        var response = await _anonymous.DeleteAsync($"/api/products/{id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await _anonymous.GetAsync($"/api/products/{id}")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Silme_olmayan_urun_icin_404_doner()
    {
        var response = await _anonymous.DeleteAsync($"/api/products/{Missing}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
