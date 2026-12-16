# Halkbank ASP.NET Core – Grup 6 (ECommerce Demo)

Bu proje, ASP.NET Core eğitimi sırasında geliştirilen bir **demo e-ticaret API** uygulamasıdır.

Her gün commit'lenen konular analiz edilir ve aşağıda ilgili günün başlığı altında açıklanarak bu dosya güncellenir.

## Teknolojiler

- .NET 10 (`net10.0`) / ASP.NET Core Web API
- Controller tabanlı API + Minimal API endpoint'leri
- Dependency Injection (Singleton / Scoped / Transient)
- Entity Framework Core 10 (Code First, Migrations) + SQLite
- Model doğrulama (Data Annotations)
- Dev Container (`.devcontainer`)

## Proje Yapısı

```text
ECommerce/
  ECommerce.slnx                 # Solution dosyası (dört projeyi içerir; Infrastructure henüz ekli değil)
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
    Contracts/                   # IRepository<T>, IProductRepository (henüz implemente edilmedi)
    Notifications/               # INotificationChannel, EmailChannel, SMSChannel, WhatsAppChannel
    Services/                    # ProductService, NotificationService
    Class1.cs                    # Şablondan kalan boş sınıf
  ECommerce.Domain/              # Domain katmanı
    Entities/                    # Product, Category, Customer, Order, OrderItem
    Class1.cs                    # Şablondan kalan boş sınıf
  ECommerce.Infrastructure/      # Altyapı katmanı: veri erişimi (slnx dışında)
    Data/AppDbContext.cs         # EF Core DbContext ve Fluent API ayarları
    Migrations/                  # init migration'ı ve model snapshot
    Class1.cs                    # Şablondan kalan boş sınıf
Demo.Solid/                      # SOLID örnekleri (console uygulaması)
  Program.cs
  SRP.cs                         # Single Responsibility
  OCP.cs                         # Open/Closed
  LSP.cs                         # Liskov Substitution
  ISP.cs                         # Interface Segregation
dotnet-tools.json                # Yerel araçlar (dotnet-ef)
DILifeTime.POC/                  # DI yaşam sürelerini gösteren MVC denemesi (solution dışında)
```

## Çalıştırma

Komutlar repo kök dizininden çalıştırılır:

```bash
dotnet run --project ECommerce/ECommerce.Api   # API (http profili: http://localhost:5020)
dotnet run --project Demo.Solid                # SOLID örnekleri
dotnet run --project DILifeTime.POC            # DI yaşam süresi denemesi
```

Test için:

- `GET /ping` → `{ "message": "Uygulama ayakta!" }`
- `GET /api/shop` → aktif ortamın `ShopSettings` değerleri
- `GET /api/shop/hata` → bilerek hata fırlatır; `500` ve JSON hata mesajı döner
- `GET /api/products` → ürün listesi
- `POST /api/products` → ürünü doğrular (geçersizse `400`), `Id` atar, listeye ekler ve tüm bildirim kanallarından haber verir (bkz. Gün 4 ve 5)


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

**Gün 3 sonundaki sınırlar** (ikinci madde Gün 4'te giderildi):

- `ProductService` hem ürün işlemlerini yapıyor hem de veriyi (veritabanı yerine geçen sahte listeyi) tutup `Id` üretiyor.
- `ProductsController` her istekte `new ProductService()` ile yeni bir servis oluşturuyor; liste her seferinde baştan kuruluyor. Bu yüzden `POST /api/products` yeni ürünü `Id = 4` ile döndürse de sonraki `GET` isteğinde bu ürün görünmez.

#### OCP (Open/Closed Principle)

> Bir nesne gelişime **açık**, değişime **kapalı** olmalıdır.

`Demo.Solid/OCP.cs` içinde `OrderManagerBefore` indirimi `switch` ile hesaplar; her yeni kart tipinde bu sınıfın değişmesi gerekir. `OrderManagerAfter` ise hesabı soyut `CardType` sınıfından türeyen `Standard`, `Silver`, `Gold` ve `Premium` sınıflarına bırakır. Yeni kart tipi eklemek için yeni bir sınıf yazmak yeterlidir. `Program.cs` iki yaklaşımı 1000 birimlik sepet üzerinde çalıştırır: `Before` (Silver) 900, `After` (Premium) 800 sonucunu verir.

### Gün 4 – 15.12.2026

**Konular:** LSP, ISP, DIP, bildirim sistemi (OCP'nin uygulaması), DI yaşam süreleri

#### ECommerce'e eklenenler

- **Bildirim sistemi:** `ECommerce.Application/Notifications` altına `INotificationChannel` arayüzü (`Name`, `SendAsync(to, message)`) ve üç kanal eklendi: `EmailChannel`, `SMSChannel`, `WhatsAppChannel`. Şimdilik gönderim yerine log yazarlar. `NotificationService`, kayıtlı tüm kanalları `IEnumerable<INotificationChannel>` olarak alır ve sırayla çağırır. Bunun için `ECommerce.Application` projesine `Microsoft.Extensions.Logging` paketi eklendi.
- **ProductsController:** `NotificationService` ve `ProductService` constructor'dan enjekte edilir. `POST /api/products` ürünü ekledikten sonra `"yeni ürün eklendi"` bildirimini gönderir.
- **Singleton `ProductService`:** `Program.cs`'te `AddSingleton<ProductService>()` olarak kaydedildi. Gün 3'teki "her istekte `new ProductService()`" sorunu giderildi; `POST` ile eklenen ürün sonraki `GET`'te de görünür (uygulama yeniden başlayana kadar).
- **Repository sözleşmeleri:** `Contracts/IRepository<T>` (`GetByIdAsync`, `ListAsync`, `AddAsync`, `Update`, `Remove`) ve onu genişleten `IProductRepository` (ada, fiyat aralığına ve kategoriye göre arama) eklendi. Henüz implementasyonu ve DI kaydı yoktur.
- **`.http` dosyası:** `GET /api/products` ve örnek `POST` isteği eklendi.

#### SOLID prensiplerinin ECommerce'teki karşılığı

| Prensip | Demo (`Demo.Solid`) | ECommerce'te uygulanışı |
| --- | --- | --- |
| **OCP** | `OCP.cs` (Gün 3) | `INotificationChannel`: yeni kanal (ör. `WhatsAppChannel`) eklemek için `NotificationService` değişmez; yeni sınıf yazılıp `Program.cs`'te kaydedilir. |
| **LSP** | `LSP.cs` | Doğrudan karşılığı yok; demo örneği. |
| **ISP** | `ISP.cs` | `IRepository<T>` genel işlemleri, `IProductRepository` yalnızca ürüne özgü aramaları taşır. |
| **DIP** | `Program.cs` yorumu | `ProductsController` somut sınıfı `new` ile üretmez, bağımlılıkları constructor'dan alır. `NotificationService` somut kanallara değil `INotificationChannel`'a bağlıdır. |

#### LSP (Liskov Substitution Principle)

> Alt sınıf, üst sınıfın yerine (özel bir kod yazmadan) kullanılabilmeli ve onun davranışını değiştirmemelidir.

`LSP.cs`'te `Square`, `Rectangle`'dan türetilirse `Width` ve `Height` birbirine bağlanır (yorum satırlarındaki override'lar); `Rectangle` bekleyen kodun varsayımı bozulur. Çözüm olarak miras kaldırıldı: `Rectangle` ve `Square` ayrı sınıflardır ve ortak `IArea` arayüzünü (`GetArea()`) uygularlar. `Geometry.GetRectangle(unit1, unit2?)` tek ölçü verilirse `Square`, iki ölçü verilirse `Rectangle` döndürür. `Program.cs` `GetRectangle(5)` ile 25 alanını yazdırır.

#### ISP (Interface Segregation Principle)

> Bir sınıf, implemente ettiği arayüzün tüm üyelerini gerçekten kullanabilmelidir. Zorunlu olmayan üyeler ayrı arayüze alınmalıdır.

`ISP.cs`'te matematik işlemleri `IMath` (`Sum`, `Multiply`, `Divide`) ve `IAdvMath` (`Pow`, `Cos`) olarak bölündü. `SimpleMath` yalnızca `IMath`'i, `ComplexMath` ikisini birden uygular. **Not:** Metotların çoğu hâlâ `NotImplementedException` fırlatıyor; örnek henüz tamamlanmadı. `Divide` `SimpleMath`'te de implemente edilmemiş.

#### DIP (Dependency Inversion Principle)

> Üst seviye modüller alt seviye modüllere bağımlı olmamalı; bağımlılıklar dışarıdan (arayüz üzerinden) verilmelidir.

`Demo.Solid/Program.cs` yorumunda bu prensibin ECommerce'te uygulandığı belirtilir. `ProductsController` ve `NotificationService` bağımlılıklarını constructor'dan alır; hangi somut sınıfın verileceğine `Program.cs`'teki DI kayıtları karar verir. `ProductService` ve `IProductRepository` arasındaki bağ henüz kurulmadı; `ProductService` hâlâ kendi sahte listesini tutuyor.

#### DI yaşam süreleri

`Program.cs`'e yaşam sürelerini açıklayan yorumlar eklendi:

| Yaşam süresi | Anlamı | Projedeki kullanım |
| --- | --- | --- |
| Singleton | Uygulama boyunca tek instance | Bildirim kanalları, `ProductService` |
| Scoped | Her HTTP isteği için bir instance | `NotificationService`, `DemoLifeTime` |
| Transient | Her ihtiyaçta yeni instance | (yorum satırında `HttpClient` örneği) |

Farkı gözle görmek için ayrı bir **`DILifeTime.POC`** MVC projesi eklendi (solution'a dahil değildir). `ISingleton`, `IScoped` ve `ITransient` her biri oluşturulurken bir `Guid` üretir. `HomeController` bunları hem doğrudan hem de `GuidService` üzerinden gösterir; sayfa yenilendiğinde Singleton `Guid`'i sabit kalır, Scoped isteğe göre, Transient ise her kullanımda değişir. Commit'e `wwwroot/lib` altındaki Bootstrap ve jQuery dosyaları da girdiği için büyük görünür.

**Bilinen noktalar:**

- `ProductService` singleton olduğundan `List<Product>` eşzamanlı isteklerde thread-safe değildir.

### Gün 5 – 16.12.2026

**Konular:** Domain modeli ve ilişkiler, model doğrulama, Infrastructure katmanı, Entity Framework Core (Code First, Fluent API, Migrations)

#### Domain entity'leri

`Product`'ın yanına `Category`, `Customer`, `Order` ve `OrderItem` eklendi.

| İlişki | Türü | Nasıl kuruldu |
| --- | --- | --- |
| `Category` → `Product` | 1 - çok | Navigation property'ler (`Category.Products`, `Product.Category`) ve `CategoryId`; EF Core konvansiyonla tanır |
| `Customer` → `Order` | 1 - çok | Navigation property'ler (`Customer.Orders`, `Order.Customer`) ve `CustomerId`; konvansiyon |
| `Order` → `OrderItem` | 1 - çok | Fluent API: `HasMany(...).WithOne().HasForeignKey(...).OnDelete(Cascade)` |

`Order.CalculateTotal()` kalemlerin `UnitPrice * Quantity` toplamını hesaplar; iş kuralı entity'nin içinde durur.

#### Model doğrulama (Validation)

`Product.Name` alanına `[Required]`, `[MaxLength(200)]` ve `[MinLength(2)]` Data Annotations'ları Türkçe hata mesajlarıyla eklendi. `ProductsController.AddProduct` içine `ModelState.IsValid` kontrolü yazıldı. `.http` dosyasındaki örnek istekte ürün adı `"A"` yapıldı; bu istek `MinLength` kuralına takılır ve `400` döner.

#### Infrastructure katmanı ve EF Core

Veri erişimi için `ECommerce.Infrastructure` projesi eklendi (`Microsoft.EntityFrameworkCore.Sqlite`). Referans yönü `Api → Infrastructure → Domain` şeklindedir; `Application` bu projeye bağımlı değildir.

- **`AppDbContext`:** `DbContextOptions<AppDbContext>` alan bir primary constructor'ı ve beş entity için `DbSet` tanımları vardır. İki soruya cevap verir: veritabanı nerede, hangi tablolar var ve nasıl ilişkili?
- **Bağlantı cümlesi:** `appsettings.json` içindeki `ConnectionStrings:Default` (`Data Source=ecommerce.db`) okunur ve `builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite(connectionString))` ile verilir. Bağlantı cümlesini `OnConfiguring` içinde koda gömmenin güvenlik açığı olduğu yorum satırlarıyla gösterildi.
- **Data Annotations ve Fluent API:** EF Core, entity'lerdeki annotation'ları şemaya da yansıtır; ancak bunların asıl amacı doğrulamadır. Veritabanı kuralları `OnModelCreating` içinde Fluent API ile yazıldı.

| Kolon | Kural | Kaynağı |
| --- | --- | --- |
| `Products.Name` | zorunlu, en fazla 200 | Data Annotations |
| `Products.Sku` | zorunlu, en fazla 50 | Fluent API |
| `Products.Price` | `decimal(8,2)` | Fluent API |
| `Categories.Name` | zorunlu, en fazla 100 | Fluent API |

`[MinLength(2)]` migration'a yansımaz; yalnızca istek doğrulanırken çalışır.

- **Migrations:** `dotnet-ef` aracı `dotnet-tools.json` ile yerel araç olarak (10.0.16) eklendi; `ECommerce.Api` projesine `Microsoft.EntityFrameworkCore.Design` paketi kuruldu. `init` migration'ı `Categories`, `Customers`, `Products`, `Orders` ve `OrderItems` tablolarını oluşturur; `ecommerce.db` dosyası da commit'e dahildir.

**Bilinen noktalar:**

- `AppDbContext` DI'a kayıtlı ama henüz hiçbir sınıf kullanmıyor. `ProductService` hâlâ bellekteki sahte listeyle çalışıyor; `IProductRepository` implemente edilmedi.
- Controller `[ApiController]` ile işaretli olduğundan geçersiz model için `400` cevabı action çalışmadan otomatik üretilir; elle yazılan `ModelState.IsValid` kontrolüne sıra gelmez.
- `OrderItem.ProductId` için foreign key yoktur; `OrderItem.Order` ve `OrderItem.Product` navigation property'leri yorum satırındadır.
- `OrderItems.UnitPrice` için `Price` gibi bir kolon tipi tanımlanmadı. SQLite `decimal(8,2)` hassasiyetini de kendisi zorlamaz.
- `Order.CalculateTotal()`, `OrderItems` yüklenmemişse (`null`) hata fırlatır.
- `ECommerce.Infrastructure` henüz `ECommerce.slnx` dosyasına eklenmedi; `Api` referansı üzerinden derlenir.
