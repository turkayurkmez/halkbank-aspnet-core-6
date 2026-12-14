# Halkbank ASP.NET Core – Grup 6 (ECommerce Demo)

Bu proje, ASP.NET Core eğitimi sırasında geliştirilen bir **demo e-ticaret API** uygulamasıdır.

Her gün commit'lenen konular analiz edilir ve aşağıda ilgili günün başlığı altında açıklanarak bu dosya güncellenir.

## Teknolojiler

- .NET 10 (`net10.0`) / ASP.NET Core Web API
- Controller tabanlı API + Minimal API endpoint'leri
- Dev Container (`.devcontainer`)

## Proje Yapısı

```text
ECommerce/
  ECommerce.slnx                 # Solution dosyası (dört projeyi içerir)
  ECommerce.Api/                 # Sunum katmanı: Web API
    Program.cs                   # Servis kayıtları, middleware pipeline
    Controllers/                 # ShopController, ProductsController
    Middlewares/                 # ExceptionHandling, Logging, RequestTiming
    Options/                     # ShopSettingsOption (Options Pattern)
    DemoLifeTime.cs              # Service lifetime demosu
    appsettings*.json            # Yapılandırma
    Properties/launchSettings.json
    ECommerce.Api.http           # Hızlı endpoint test dosyası
  ECommerce.Application/         # Uygulama katmanı
    Services/ProductService.cs
    Class1.cs                    # Şablondan kalan boş sınıf
  ECommerce.Domain/              # Domain katmanı
    Entities/Product.cs
    Class1.cs                    # Şablondan kalan boş sınıf
Demo.Solid/                      # SOLID örnekleri (console uygulaması)
  Program.cs
  SRP.cs                         # Single Responsibility
  OCP.cs                         # Open/Closed
```

## Çalıştırma

Komutlar repo kök dizininden çalıştırılır:

```bash
dotnet run --project ECommerce/ECommerce.Api   # API (http profili: http://localhost:5020)
dotnet run --project Demo.Solid                # SOLID örnekleri
```

Test için:

- `GET /ping` → `{ "message": "Uygulama ayakta!" }`
- `GET /api/shop` → aktif ortamın `ShopSettings` değerleri
- `GET /api/shop/hata` → bilerek hata fırlatır; `500` ve JSON hata mesajı döner
- `GET /api/products` → ürün listesi
- `POST /api/products` → gönderilen ürüne `Id` atayıp geri döner (kalıcı değildir, bkz. Gün 3)

---

## Eğitim Günlüğü

### Gün 1 – 10.12.2026

**Konular:** Proje kurulumu, Dev Container, middleware ve request pipeline

- **Geliştirme ortamı:** Dev Container yapılandırması ve .NET için `.gitignore` eklendi.
- **Proje oluşturma:** `ECommerce.Api` Web API projesi (`net10.0`, Nullable ve ImplicitUsings açık) ve `ECommerce.slnx` solution'ı oluşturuldu. Şablonla gelen `appsettings*.json`, `launchSettings.json` ve `.http` dosyası projeye dahil edildi.
- **Sadeleştirme:** Şablondaki OpenAPI yapılandırması ve örnek `WeatherForecast` endpoint'i `Program.cs`'ten kaldırılarak temiz bir başlangıç yapıldı.
- **Uygulama başlangıcı:** `WebApplication.CreateBuilder` ile `builder` (servis kayıt/konfigürasyon alanı) ve `builder.Build()` ile `app` (request pipeline'ın başladığı yer) kavramları işlendi; `AddControllers()` ve `MapControllers()` eklendi.
- **Middleware ve pipeline sırası:** `app.Use` ile iki özel middleware yazıldı:
  1. İstek geldiğinde loglayan (`1. BİLGİ`) ve yanıt dönerken metot/path/status code'u loglayan (`4. dikkat`) middleware.
  2. `Stopwatch` ile isteğin süresini ölçen (`2.` ve `3.` log) middleware.

  `await next(context)` öncesi kod istek yönünde, sonrası yanıt yönünde çalıştığı için log sırası 1 → 2 → 3 → 4 olur.
- **Endpoint:** `app.MapGet("/ping", ...)` ile uygulamanın ayakta olduğunu gösteren basit bir minimal API endpoint'i eklendi.
- **Launch ayarı:** `launchSettings.json` içindeki uygulama URL'si güncellendi.

### Gün 2 – 11.12.2026

**Konular:** Class tabanlı middleware, service lifetime, Options Pattern ve ortama göre yapılandırma

- **Class tabanlı middleware:** `Program.cs`'teki inline `app.Use` kodları `LoggingMiddleware` ve `RequestTimingMiddleware` sınıflarına taşındı ve `app.UseMiddleware<T>()` ile kaydedildi. *Naming convention*: sınıf adının `Middleware` ile bitmesi ve `InvokeAsync(HttpContext, ...)` metodunun bulunması ASP.NET'in bunu middleware olarak tanımasını sağlar. Log sırası (1 → 2 → 3 → 4) değişmedi.
- **Service lifetime:** Middleware nesnesi her zaman **singleton**'dır. Bu yüzden singleton olmayan bağımlılıklar (ör. `builder.Services.AddScoped<DemoLifeTime>()` ile kaydedilen `DemoLifeTime`) constructor yerine `InvokeAsync` metot parametresi olarak alınır (`ILogger<T>` de aynı şekilde enjekte edilir).
- **Options Pattern:** `ShopSettingsOption` sınıfı (`StoreName`, `Currency`, `MaxOrderItems`) `appsettings.json` içindeki `ShopSettings` bölümüne `builder.Services.Configure<ShopSettingsOption>(builder.Configuration.GetSection(ShopSettingsOption.Section))` ile bağlandı. Değer, `IOptions<ShopSettingsOption>` üzerinden constructor'da enjekte edilip `.Value` ile okunur.
- **ShopController:** `[ApiController]` ve `api/[controller]` rotasıyla `GET /api/shop` endpoint'i eklendi; ayarları `Ok(_option)` ile JSON döner.
- **Ortama göre yapılandırma:** `appsettings.json` (EUR, 15), `appsettings.Development.json` (USD, 15) ve `appsettings.Production.json` (TRY, 50) dosyalarında farklı `ShopSettings` değerleri tanımlandı; aktif ortama göre ilgili dosya temel ayarların üzerine yazılır. `launchSettings.json` profilleri eklendi.
- **Konfigürasyon okuma:** `app.Configuration["ShopSettings:Curency"]` ile anahtar okuma ve loglama gösterildi (anahtarda yazım hatası olduğundan değer boş gelir; doğrusu `Currency`).

### Gün 3 – 14.12.2026

**Konular:** Global hata yönetimi, SOLID (SRP ve OCP), katmanlı proje yapısı

- **Proje düzeni:** API ve solution dosyası `ECommerce/` klasörüne taşındı. Solution'a `Demo.Solid`, `ECommerce.Application` ve `ECommerce.Domain` projeleri eklendi.
- **Global hata yönetimi:** `ExceptionHandlingMiddleware` pipeline'ın en başına eklendi. `await next(...)` çağrısını `try/catch` içine alarak sonraki adımlarda fırlatılan hataları loglar ve `500` ile JSON mesajı döner; yanıt yazılmaya başlamışsa hatayı yeniden fırlatır. Denemek için `GET /api/shop/hata` endpoint'i eklendi.

#### SRP (Single Responsibility Principle)

> Her nesnenin yalnızca bir sorumluluğu olmalıdır; bir sınıfı değiştirmek için tek bir sebebiniz olmalı.

**Örnek (`Demo.Solid/SRP.cs`):** `AddNewProductScreenBefore` ürün ekleme, e-posta gönderme ve ekran rengini değiştirme işlerini tek sınıfta topluyor. `After` versiyonunda veritabanı işi `DbOperations`, e-posta işi `MailSender` sınıfına devredildi.

**ECommerce'te uygulanışı:** Ürün yönetimi üç projeye bölündü. Bağımlılık yönü `Api → Application → Domain` şeklindedir; `Domain` hiçbir projeye bağımlı değildir.

| Sınıf | Katman | Sorumluluğu | Değişme sebebi |
| --- | --- | --- | --- |
| `Product` | Domain | Ürünün veri modeli | Ürün tanımının değişmesi |
| `ProductService` | Application | Ürün işlemleri (listeleme, ekleme, `Id` ile bulma) | Ürün işlem kurallarının değişmesi |
| `ProductsController` | Api | İsteği karşılamak, servise yönlendirmek, sonucu iletmek | HTTP sözleşmesinin değişmesi |

Aynı yaklaşım middleware'lerde de görülür:

| Middleware | Tek işi |
| --- | --- |
| `ExceptionHandlingMiddleware` | İşlenmeyen hataları yakalamak |
| `LoggingMiddleware` | İstek ve yanıtı loglamak |
| `RequestTimingMiddleware` | İstek süresini ölçmek |

Bu sayede controller'ların içine `try/catch`, loglama veya süre ölçme kodu yazmak gerekmez.

**Şu anki sınırlar:**

- `ProductService` hem ürün işlemlerini yapıyor hem de veriyi (veritabanı yerine geçen sahte listeyi) tutup `Id` üretiyor.
- `ProductsController` her istekte `new ProductService()` ile yeni bir servis oluşturuyor; liste her seferinde baştan kuruluyor. Bu yüzden `POST /api/products` yeni ürünü `Id = 4` ile döndürse de sonraki `GET` isteğinde bu ürün görünmez.

#### OCP (Open/Closed Principle)

> Bir nesne gelişime **açık**, değişime **kapalı** olmalıdır.

`Demo.Solid/OCP.cs` içinde `OrderManagerBefore` indirimi `switch` ile hesaplar; her yeni kart tipinde bu sınıfın değişmesi gerekir. `OrderManagerAfter` ise hesabı soyut `CardType` sınıfından türeyen `Standard`, `Silver`, `Gold` ve `Premium` sınıflarına bırakır. Yeni kart tipi eklemek için yeni bir sınıf yazmak yeterlidir. `Program.cs` iki yaklaşımı 1000 birimlik sepet üzerinde çalıştırır: `Before` (Silver) 900, `After` (Premium) 800 sonucunu verir.
