# Halkbank ASP.NET Core – Grup 6 (ECommerce Demo)

Bu proje, ASP.NET Core eğitimi sırasında geliştirilen bir **demo e-ticaret API** uygulamasıdır. Tamamlanmıştır

Her gün commit'lenen konular analiz edilir ve aşağıda ilgili günün başlığı altında açıklanarak bu dosya güncellenir.

## Teknolojiler

- .NET 10 (`net10.0`) / ASP.NET Core Web API
- Controller tabanlı API + Minimal API endpoint'leri
- Dependency Injection (Singleton / Scoped / Transient)
- Entity Framework Core 10 (Code First, Migrations) + SQLite
- Model doğrulama (Data Annotations) + FluentValidation (`CreateProductRequestValidator`)
- Repository Pattern + Dependency Inversion (`IProductRepository` → `ProductRepository`)
- Generic Repository + Unit of Work (`IUnitOfWork` → `UnitOfWork`)
- Mapster (nesne eşleme)
- Vertical Slice (feature klasörü + handler)
- MediatR 15 (Mediator, `IRequestHandler`, Pipeline Behavior, Command / Query ayrımı)
- JWT Bearer kimlik doğrulama (`Microsoft.AspNetCore.Authentication.JwtBearer`)
- Rol tabanlı ve policy tabanlı yetkilendirme (`IAuthorizationRequirement`, `AuthorizationHandler`)
- OpenAPI + Scalar (API dokümantasyon arayüzü)
- ProblemDetails ile merkezi hata yanıtları
- Serilog (yapılandırılmış loglama; Console, File ve Seq sink'leri)
- Seq (log arama arayüzü)
- xUnit, FluentAssertions, Moq (unit test)
- `WebApplicationFactory` + geçici SQLite (integration test)
- Dev Container + Docker Compose (`.devcontainer`)

## Proje Yapısı

```text
.devcontainer/                   # devcontainer.json + docker-compose.yml (app ve seq servisleri)
ECommerce/
  ECommerce.slnx                 # Solution dosyası (beş projeyi içerir; Infrastructure henüz ekli değil)
  ECommerce.Api/                 # Sunum katmanı: Web API
    Program.cs                   # Servis kayıtları, middleware pipeline
    Controllers/                 # ShopController, ProductsController, AuthController, OrdersController
    Authorization/               # MinimumAgeRequirement, MinimumAgeHandler
    OpenApi/                     # Bearer için OpenAPI transformer'ları
    Middlewares/                 # ExceptionHandling, RequestTiming, Logging (artık kullanılmıyor)
    Options/                     # ShopSettingsOption (Options Pattern)
    DemoLifeTime.cs              # Service lifetime demosu
    appsettings*.json            # Yapılandırma
    Properties/launchSettings.json
    logs/                        # Serilog dosya logları (git'e dahil değil)
    ECommerce.Api.http           # Hızlı endpoint test dosyası
  ECommerce.Application/         # Uygulama katmanı
    Auth/                        # AppUser, InMemoryUserStore, JwtService
    Feature/Auth/Login/          # LoginRequest, validator ve handler
    Feature/Auth/Register/       # RegisterUserRequest, validator ve handler
    Feature/Products/Commands/
      CreateProduct/             # CreateProductCommandHandler (ilk vertical slice)
    Feature/Products/Queries/
      GetProduct/                # GetProductByIdRequest, GetProductQueryHandler
    Behaviors/                   # ValidationBehavior (MediatR pipeline)
    Notifications/               # INotificationChannel, EmailChannel, SMSChannel, WhatsAppChannel
    Requests/                    # CreateProductRequest (command) ve CreateProductResponse
    Responses/                   # ProductResponseWithCategory, ProductSample (çıkış DTO'ları)
    Validators/                  # CreateProductRequestValidator (FluentValidation)
    Mapping/                     # ProductMappingConfig (Mapster IRegister örneği)
    Services/                    # IProductService, ProductService, NotificationService
    Class1.cs                    # Şablondan kalan boş sınıf
  ECommerce.Tests/               # Test projesi (bkz. Gün 14)
    Domain/                      # OrderTests
    Services/                    # ProductServiceTests
    Features/Products/           # CreateProductCommandHandler testi
    Integration/                 # ApiFactory ve endpoint testleri
  ECommerce.Domain/              # Domain katmanı
    Contracts/                   # IRepository<T>, IProductRepository, IUnitOfWork
    Entities/                    # Product, Category, Customer, Order, OrderItem
    Class1.cs                    # Şablondan kalan boş sınıf
  ECommerce.Infrastructure/      # Altyapı katmanı: veri erişimi (slnx dışında)
    Data/                        # AppDbContext (Fluent API), DataSeeder (başlangıç verisi)
    Repositories/                # Repository<T>, ProductRepository, UnitOfWork
    Migrations/                  # init, product_orderitem ve what_is migration'ları, model snapshot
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
dotnet test ECommerce/ECommerce.slnx           # unit ve integration testleri (bkz. Gün 14)
```

Dev Container açıldığında Seq de birlikte başlar. Loglar host'ta `http://localhost:5341` adresindeki Seq arayüzünden izlenir; uygulama container içinden aynı porta log gönderir (bkz. Gün 13).

Test için:

- `GET /ping` → `{ "message": "Uygulama ayakta!" }`
- `GET /api/shop` → aktif ortamın `ShopSettings` değerleri
- `GET /api/shop/hata` → bilerek hata fırlatır; `500` ve ProblemDetails yanıtı döner (bkz. Gün 13)
- `GET /api/products` → ürün listesi (artık SQLite veritabanından gelir)
- `POST /api/auth/login` → e-posta ve şifreyle JWT üretir (`{ accessToken, expiresAt }`)
- `POST /api/auth/register` → `Customer` rolünde kullanıcı oluşturur; `201` ve token döner (bkz. Gün 12)
- `POST /api/products` → yalnızca `Admin` rolü (token yoksa `401`, rol uygun değilse `403`). İsteği MediatR ile handler'a gönderir; geçersizse `400` (`ValidationProblem`), geçerliyse kaydedip `201` ve `{ id, name, price, createdDate }` döner, tüm bildirim kanallarından haber verir (bkz. Gün 10)
- `POST /api/orders` → `MinimumAge18` policy'si ile korunur; yetki geçilirse `200` döner (henüz sipariş oluşturmaz, bkz. Gün 12)
- `GET /api/products/{id}` → tek ürün (`{ id, name, sku, price, stock, categoryId }`); yoksa `404`
- `PUT /api/products/{id}` → ürünü günceller; `DELETE /api/products/{id}` → siler (`204`, yoksa `404`)
- `GET /api/products/categories/{categoryId}` → kategorideki ürünler, kategori adıyla (bkz. Gün 9)
- `GET /scalar` ve `GET /openapi/v1.json` → API dokümantasyonu (yalnızca Development ortamında, bkz. Gün 6)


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

### Gün 6 – 17.12.2026

**Konular:** Foreign key ve ikinci migration, seed data, Repository Pattern ve DIP'in tamamlanması, async servis katmanı, `AsNoTracking`, OpenAPI ve Scalar

#### OrderItem → Product foreign key'i ve yeni migration

Gün 5'te eksik bırakılan `OrderItem.ProductId` ilişkisi `AppDbContext.OnModelCreating` içinde Fluent API ile kuruldu:

```csharp
modelBuilder.Entity<OrderItem>().HasOne<Product>()
                                .WithMany()
                                .HasForeignKey(i => i.ProductId)
                                .OnDelete(DeleteBehavior.Restrict);
```

- `HasOne<Product>().WithMany()`: navigation property tanımlamadan ilişkiyi yalnızca foreign key üzerinden kurar.
- `DeleteBehavior.Restrict`: siparişte kullanılmış bir ürün silinemez. `Order → OrderItem` ilişkisindeki `Cascade`'in tersine, burada geçmiş siparişlerin bozulması engellenir.
- `product_orderitem` migration'ı (`IX_OrderItems_ProductId` indeksi ve `FK_OrderItems_Products_ProductId` kısıtı) oluşturuldu. `Up` ve `Down` metotlarıyla geri alınabilir bir şema değişikliği olduğu görüldü.

#### Seed data (`DataSeeder`)

`ECommerce.Infrastructure/Data/DataSeeder.cs` ilk çalıştırmada veritabanını hazırlar:

1. `Database.MigrateAsync()` bekleyen migration'ları uygular.
2. Her tablo için `AnyAsync()` kontrolü yapılır; tablo boşsa başlangıç verisi eklenir. Böylece seed her çalıştırmada tekrar etmez.
3. Önce kategoriler (Elektronik, Giyim, Kitap) kaydedilir. `SaveChangesAsync()` sonrası `Id`'ler oluştuğu için ürünler `CategoryId = electronics.Id` gibi bu değerlerle bağlanır; ardından 3 ürün ve 3 müşteri eklenir.

`Program.cs`'te yalnızca **Development** ortamında, bir `scope` açılarak çağrılır (`DbContext` scoped olduğu için `app.Services` üzerinden doğrudan alınamaz). Kodun yorumunda `SaveChanges`'in *change tracking* mantığı da anlatılır: `DbSet`'lerdeki ekleme, güncelleme ve silme değişikliklerini izler ve veritabanına yazar.

#### Repository Pattern ve DIP'in tamamlanması

- **Sözleşmelerin taşınması:** `IRepository<T>` ve `IProductRepository`, `ECommerce.Application/Contracts`'tan `ECommerce.Domain/Contracts`'a taşındı (namespace `ECommerce.Domain.Contracts`). Sözleşme domain'e, uygulaması dış katmana ait olur; böylece `Infrastructure`, `Application`'a bağımlı olmadan arayüzü uygulayabilir.
- **`ProductRepository`** (`ECommerce.Infrastructure/Repositories`): `AppDbContext`'i primary constructor ile alır. `AddAsync` (`Products.AddAsync` + `SaveChangesAsync`) ve `ListAsync` implemente edildi; diğer metotlar henüz `NotImplementedException` fırlatıyor.
- **`IProductService`:** `ProductService` artık arayüz üzerinden kullanılır (`AddProductAsync`, `GetProductAsync`, `GetProductsAsync`). Sahte liste kaldırıldı (yorum satırına alındı); servis `IProductRepository`'yi constructor'dan alır. `Id` üretimi artık veritabanına aittir.
- **`ProductsController`** artık somut `ProductService` yerine `IProductService`'e bağlıdır ve metotları `await` ile çağırır (gereksiz `await Task.CompletedTask` satırları silindi).

Bağımlılık zinciri ve DI kayıtları:

```text
ProductsController → IProductService → IProductRepository → AppDbContext
                      (ProductService)   (ProductRepository)
```

```csharp
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
```

Kayıt, Gün 4'teki `AddSingleton<ProductService>()` yerine **Scoped** yapıldı; çünkü `AppDbContext` scoped'dır ve singleton bir servis scoped bağımlılığı tutamaz. Bu, Gün 4'teki "thread-safe olmayan `List<Product>`" sorununu da ortadan kaldırdı. Böylece Gün 4'teki DIP notu ("`ProductService` ile `IProductRepository` arasındaki bağ kurulmadı") kapandı.

#### `AsNoTracking`

`ListAsync` içinde `context.Products.AsNoTracking().ToListAsync()` kullanıldı. Yalnızca okunan (güncellenmeyecek) veriler için EF Core'un change tracker'a kayıt tutması gerekmez; bu da sorguyu daha hızlı ve hafif yapar.

#### OpenAPI ve Scalar

- `Scalar.AspNetCore` (3.5.2) paketi eklendi; `builder.Services.AddOpenApi()` ile OpenAPI belgesi üretilir.
- Development ortamında `app.MapOpenApi()` (belge: `/openapi/v1.json`) ve `app.MapScalarApiReference(...)` (arayüz: `/scalar`, tema `BluePlanet`) eşlenir. Endpoint'ler tarayıcıdan denenebilir.

**Bilinen noktalar:**

- `ProductRepository`'de `GetByIdAsync`, `Update`, `Remove`, `SearchAsync` ve `GetProductsByCategory` henüz yazılmadı; bu yüzden `IProductService.GetProductAsync` çağrılırsa hata alınır.
- `Program.cs`'teki `ShopSettings:Curency` yazım hatası sürüyor.
- `DataSeeder`'da ürün ve müşteri ekleme tek bir `SaveChangesAsync` ile kaydedilir; müşteri bloğu ürün bloğundan bağımsız kontrol edilir.
- `ecommerce.db` her çalıştırmada değiştiği için commit'lerde ikili dosya farkı olarak görünür.
- `ECommerce.Infrastructure` hâlâ `ECommerce.slnx` dosyasında yok.

### Gün 7 – 18.12.2026

**Konular:** REST'e uygun `201 Created` yanıtı, `GET /api/products/{id}`, Eager Loading / Lazy Loading ve N+1 sorunu, çoklu `Include` / `ThenInclude`, JSON döngüsel referans ayarı, Generic Repository (`Repository<T>`), `IEntity` işaretleyici arayüzü, `Expression` ile filtreleme

#### `GET /api/products/{id}` ve `CreatedAtAction`

`ProductsController`'a tek ürün getiren `Get(int id)` action'ı eklendi:

```csharp
[HttpGet("{id:int}")]
public async Task<IActionResult> Get(int id)
{
    var product = await productService.GetProductAsync(id);
    if (product is null)
        return NotFound(new { message = $"{id} id'li ürün bulunamadı" });
    return Ok(product);
}
```

- `{id:int}` **route constraint**'tir; `id` sayı değilse bu action eşleşmez.
- Ürün yoksa `404 Not Found` döner (gövdede mesaj nesnesi ile).
- `AddProduct` artık `Ok(product)` (200) yerine `CreatedAtAction(nameof(Get), new { id = product.Id }, product)` döndürür. Yanıt `201 Created` olur ve `Location` başlığına yeni kaynağın adresi (`.../api/products/8`) yazılır. İstemci, eklediği kaynağa nereden ulaşacağını bu başlıktan öğrenir.

#### Eager Loading, Lazy Loading ve N+1

`ProductRepository.GetByIdAsync` içinde kategoriyi de getirmek için `Include` kullanıldı:

```csharp
context.Products.AsNoTracking().Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
```

- **Eager Loading:** İlişkili veri, geliştirici `Include` ile istediğinde `JOIN` ile tek sorguda getirilir. Bu projede tercih edilen yöntemdir.
- **Lazy Loading:** Navigation property'ye ilk erişildiğinde ayrı bir sorgu çalışır. Bir listedeki her kayıt için ayrı sorgu atılması **N+1 sorunu**na yol açar; bu yüzden istenmez ve projede açılmamıştır.

#### Çoklu join: `OrderRepository`

`ECommerce.Infrastructure/Repositories/OrderRepository.cs` içindeki `GetOrder(int id)` metodu, zincirleme join'in nasıl yazıldığını göstermek için eklendi (şu an hiçbir yerden çağrılmıyor ve DI'a kayıtlı değil):

```csharp
db.Orders.AsNoTracking()
         .Include(o => o.OrderItems)      // Orders → OrderItems
         .ThenInclude(i => i.Product)     // OrderItems → Products
         .ThenInclude(p => p.Category)    // Products → Categories
         .FirstOrDefault(o => o.Id == id);
```

`Include` ilk ilişkiyi, `ThenInclude` bir önceki ilişkinin içindeki bir sonrakini yükler. Bunun için `OrderItem.Product` navigation property'sinin yorumdan çıkarılması gerekti (`OrderItem.Order` hâlâ yorum satırında).

#### Döngüsel referans ve JSON ayarı

`Order → OrderItems → Product → Category → Products …` gibi ilişkilerde nesne grafiği kendine döner ve JSON serileştirme hata verir. `Program.cs`'te çözüm olarak:

```csharp
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
```

`IgnoreCycles`, döngüye giren referansı `null` yazarak serileştirmeyi sürdürür.

#### Generic Repository ve `IEntity`

Her varlık için aynı CRUD kodunu yeniden yazmamak için ortak bir taban sınıf çıkarıldı:

- **`IEntity`** (`ECommerce.Domain/Entities`): Gövdesi boş, yalnızca **işaretleyici (marker)** bir arayüzdür. `Product`, `Category`, `Customer`, `Order` ve `OrderItem` bunu uygular.
- **`IRepository<T>`** kısıtı `where T : class, IEntity, new()` oldu; böylece yalnızca domain varlıkları için repository açılabilir.
- **`Repository<T>`** (`Infrastructure/Repositories`): `AddAsync`, `GetByIdAsync` (`FindAsync`), `ListAsync`, `Update` ve `Remove` metotlarını bir kez yazar. `Db.Set<T>()` ile ilgili `DbSet`'e ulaşır; `Db` ve `Set` `protected` olduğundan türeyen sınıflar kullanabilir.
- **`ProductRepository`**, `Repository<Product>`'tan türeyip `IProductRepository`'yi uygular. Artık yalnızca ürüne özgü metotları yazar: `GetProductsByCategory` (`Include` + `Where`), `SearchAsync(string name)` ve `SearchAsync(decimal min, decimal max)`. Gün 6'daki `NotImplementedException` fırlatan metotlar böylece dolmuş oldu.

```text
IRepository<T>  ←  Repository<T>  ←  ProductRepository  (+ IProductRepository)
```

#### `Expression<Func<T, bool>>` ile filtreleme

`ListAsync(Expression<Func<T, bool>> predicate = null)` imzası filtreyi dışarıdan alır. `Func` yerine `Expression` kullanıldığı için EF Core koşulu C# kodu olarak bellekte değil, **SQL `WHERE` ifadesine çevirerek** veritabanında çalıştırır. `predicate` verilmezse tüm kayıtlar gelir. Örnek: `ListAsync(p => p.Price >= min && p.Price <= max)`.

**Bilinen noktalar:**

- `Repository<T>.GetByIdAsync` artık `FindAsync` kullanır; Gün 7'nin ilk commit'indeki `Include(p => p.Category)` kayboldu. Bu yüzden `GET /api/products/{id}` kategoriyi `null` döndürür. (Gün 11'de yanıt `ProductResponse` oldu; artık yalnızca `categoryId` döner.)
- `SearchAsync(string name)` içindeki `Name.Contains(name, StringComparison.OrdinalIgnoreCase)` EF Core tarafından SQL'e çevrilemeyebilir; çalışma anında hata verebilir. `EF.Functions.Like` ya da `ToLower().Contains(...)` düşünülmeli.
- `ProductRepository.cs` içinde kullanılmayan `using ECommerce.Infrastructure.Migrations;` satırı var.
- `Repository<T>.Update` ve `Remove` metotları senkron `SaveChanges` çağırır; `AddAsync` ise asenkrondur.
- `OrderRepository` henüz arayüze bağlanmadı ve DI'a kaydedilmedi.
- `IEntity` içinde `Id` tanımlı değil; `GetByIdAsync` bu yüzden `FindAsync`'e dayanır.

### Gün 8 – 21.12.2026

**Konular:** Unit of Work deseni, `SaveChanges`'in repository'den servise taşınması, `PUT` ile güncelleme, `IsExistAsync` ve `DELETE`, `IEntity.Id`, silme davranışı (`Cascade` / `Restrict`) ve yeni migration, DTO (`CreateProductRequest`), FluentValidation

#### Unit of Work (`IUnitOfWork`)

Önceki günlerde `Repository<T>` her `AddAsync`/`Update`/`Remove` çağrısında kendi `SaveChanges`'ini çalıştırıyordu. Bu, birden fazla repository'yi içeren bir işlemin tek bütün olarak kaydedilmesini engeller. Çözüm olarak:

- `Repository<T>` içindeki `SaveChanges` çağrıları yorum satırına alındı; repository artık yalnızca değişikliği **izlemeye** alır.
- `IUnitOfWork` (Domain) ve `UnitOfWork` (Infrastructure) eklendi. `ProductRepository`, `CategoryRepository`, `CustomerRepository` özelliklerini ve tek bir `SaveChangesAsync()` metodunu sunar.
- Repository'ler `??=` ile **tembel (lazy)** oluşturulur ve hepsi aynı `AppDbContext` örneğini paylaşır; bu yüzden tek `SaveChangesAsync` hepsinin değişikliğini bir işlemde yazar.
- `Program.cs`'te `IProductRepository` kaydı kaldırıldı, yerine `AddScoped<IUnitOfWork, UnitOfWork>()` geldi. `ProductService` artık `IUnitOfWork` alır ve kaydetmeyi kendisi çağırır.

```text
ProductService → IUnitOfWork → (ProductRepository, Repository<Category>, Repository<Customer>) → AppDbContext
```

`ProductService`'e ürüne göre kategori listeleme, ada göre ve fiyat aralığına göre arama metotları da eklendi (repository'deki metotlara yönlendirir).

#### Güncelleme: `PUT /api/products`

`UpdateProduct(int id, Product product)` action'ı eklendi. Route'tan gelen `id` ile gövdedeki `product.Id` farklıysa `400 Bad Request` döner. `ProductService.UpdateAsync`, kaydın var olup olmadığını kontrol eder; yoksa `null` döner, varsa `Update` + `SaveChangesAsync` çalıştırır.

#### Varlık kontrolü ve silme: `DELETE /api/products`

- `IEntity` artık `int Id { get; set; }` içerir (Gün 7'de boş işaretleyiciydi). Böylece genel kodda `Id` kullanılabilir.
- `IRepository<T>`'ye `IsExistAsync(int id)` eklendi; `Repository<T>` içinde `Set.AnyAsync(x => x.Id == id)` ile yazıldı. Tüm kaydı çekmeden yalnızca var/yok bilgisini almak için `Any` kullanılır.
- `Delete(int id)` action'ı: kayıt silindiyse `204 No Content`, bulunamadıysa `400 Bad Request` döner (Gün 9'da `404 Not Found` oldu).

#### Silme davranışı ve migration

`OrderItem → Product` ilişkisindeki Fluent API yapılandırması (`OnDelete(DeleteBehavior.Restrict)`) yorum satırına alındı. EF Core ilişkiyi convention ile bulur ve zorunlu dış anahtarda varsayılan olarak `Cascade` kullanır. `what_is` adlı yeni migration `FK_OrderItems_Products_ProductId` kısıtını `Restrict`'ten `Cascade`'e çevirir. `OrderItem.Product` navigation property'si de nullable (`Product?`) yapıldı.

- **Restrict:** Siparişte kullanılan ürünün silinmesi engellenir.
- **Cascade:** Ürün silinince ilgili sipariş satırları da silinir.

#### DTO ve FluentValidation

`POST` artık doğrudan `Product` entity'sini değil `CreateProductRequest` record'unu alır:

```csharp
public record CreateProductRequest(string Name, string Sku, decimal Price, int Stock, int CategoryId);
```

Entity'yi dışa açmak istemci tarafından `Id` gibi alanların ayarlanmasına yol açar (over-posting); DTO yalnızca istemcinin göndermesi gereken alanları taşır. `ProductService.AddProductAsync` bu isteği `Product`'a dönüştürür.

Doğrulama `CreateProductRequestValidator : AbstractValidator<CreateProductRequest>` ile yapılır:

| Alan | Kural |
|---|---|
| `Name` | Boş olamaz, 2–200 karakter |
| `Price` | 0'dan büyük |
| `Stock` | Negatif olamaz |

- `AddValidatorsFromAssemblyContaining<CreateProductRequestValidator>()` ile assembly'deki tüm validator'lar DI'a kaydedilir.
- Controller `IValidator<CreateProductRequest>` alır ve `ValidateAsync` çağırır; geçersizse `{ Ozellik, Hata }` listesiyle `400` döner. Data Annotations'a göre kurallar entity'den ayrılır ve koşullu/karmaşık kural yazmak kolaylaşır.
- `AddProduct` artık servisin döndürdüğü kayıtla `CreatedAtAction` çağırır.

**Bilinen noktalar** (ilk, ikinci ve dördüncü madde Gün 9'da giderildi):

- `[HttpPut]` ve `[HttpDelete]` route şablonu içermez; `id` query string'den gelir (`PUT /api/products?id=5`). `{id:int}` kullanılabilir.
- `Delete` bulunamayan kayıt için `404` yerine `400` döndürür.
- `UpdateProduct` hâlâ `Product` entity'sini alır; bulunamazsa `UpdateAsync` `null` döner ama controller yine `200 OK` yazar. Update için de DTO + validator düşünülmeli.
- `Sku` için doğrulama kuralı yok (örnek istekte boş `sku` geçer); `CategoryId`'nin var olup olmadığı da kontrol edilmiyor.
- `what_is` migration adı içeriği anlatmıyor; ve `Cascade`, sipariş geçmişini sessizce silebilir. Gerçek projede `Restrict` tercih edilir.
- `UnitOfWork.SaveChangesAsync` içindeki `catch`, aynı istisnayı yeniden oluşturup fırlatır; orijinal stack trace kaybolur. `throw;` yeterlidir.
- `IUnitOfWork` içinde `OrderRepository` yok.
- `ecommerce.db` dosyası git'e dahil ve her çalıştırmada değişiyor.

### Gün 9 – 22.12.2026

**Konular:** Route parametreli `PUT` / `DELETE`, FluentValidation ile veritabanı kontrollü (async) kurallar, response DTO, kategoriye göre ürün listeleme, Mapster ile nesne eşleme

#### Route düzeltmeleri ve doğru status code

- `UpdateProduct` ve `Delete` action'ları `[HttpPut("{id:int}")]` ve `[HttpDelete("{id:int}")]` oldu. `id` artık query string'den değil adresten gelir (`PUT /api/products/5`).
- `Delete`, bulunamayan kayıt için `400 Bad Request` yerine `404 Not Found` döner. `400` isteğin hatalı olduğunu, `404` ise kaynağın olmadığını anlatır.

#### Veritabanına bakan doğrulama kuralları

`CreateProductRequestValidator` constructor'dan `IUnitOfWork` alır; validator'lar DI'dan üretildiği için bağımlılık enjekte edilebilir.

| Alan | Kural |
|---|---|
| `CategoryId` | Kategoriler tablosunda bulunmalı (`CategoryRepository.IsExistAsync`) |
| `Sku` | Boş olamaz; `^[A-Z0-9-]{4,20}$` desenine uymalı; başka bir üründe kullanılmamalı |

```csharp
RuleFor(x => x.CategoryId)
    .MustAsync(async (id, _) => await uow.CategoryRepository.IsExistAsync(id))
    .WithMessage(x => $"{x.CategoryId} id'li kategori, Kategoriler tablosunda yok!");
```

- `MustAsync`, asenkron (veritabanı gibi G/Ç gerektiren) kurallar içindir. Böyle bir validator `ValidateAsync` ile çalıştırılmalıdır; controller bunu zaten yapıyor.
- `Matches` regular expression ile biçim kontrolü yapar.
- `WithMessage(x => ...)` biçimi, hata mesajında gönderilen değeri kullanmayı sağlar.

#### Response DTO ve kategoriye göre listeleme

`GET /api/products/categories/{categegoryId}` endpoint'i eklendi. Entity yerine yalnızca istemcinin ihtiyaç duyduğu alanları taşıyan bir record döner:

```csharp
public record ProductResponseWithCategory(int Id, string Name, string Sku, decimal Price, int Stock, string CategoryName);
```

Request DTO'su giren veriyi, response DTO'su ise çıkan veriyi sınırlar. `IProductService.GetProductsByCategoryAsync` artık `Product` yerine bu tipin listesini döndürür. Kategori adı, repository'deki `Include(p => p.Category)` sayesinde yüklü gelir.

#### Mapster

Alanları tek tek elle atayan kod (yorum satırında bırakıldı) `Mapster` (10.0.16) ile değiştirildi:

```csharp
var product  = productRequest.Adapt<Product>();
var response = products.Adapt<IReadOnlyList<ProductResponseWithCategory>>();
```

- Aynı adlı özellikler konfigürasyon gerekmeden eşlenir.
- `CategoryName`, *flattening* kuralıyla `Category.Name`'den doldurulur.

**Özel eşleme (`IRegister`):** Ad eşleşmesinin yetmediği durumlar için `ProductMappingConfig` yazıldı. `ProductSample.StockLevel` alanını stoğa göre hesaplar:

```csharp
config.NewConfig<Product, ProductSample>()
      .Map(dest => dest.StockLevel, src => src.Stock > 50 ? "Green" : "Red");
```

Bu sınıf yalnızca gösterim amaçlıdır: `ProductSample` hiçbir yerde kullanılmaz ve `Program.cs`'teki kayıt satırları (`Scan`, `AddMapster`, `Compile`) yorumdadır. Yorumdaki `RequireDestinationMemberSource(true)` açılırsa, hedefteki bir alanın kaynağı bulunamadığında Mapster hata verir.

**Bilinen noktalar:**

- SKU tekilliği yalnızca validator'da kontrol edilir; veritabanında unique index yoktur. Aynı anda gelen iki istek aynı SKU'yu kaydedebilir.
- SKU kontrolü `ListAsync(...).Count` ile eşleşen kayıtları belleğe çeker; yalnızca var/yok bilgisi için `Any` yeterlidir.
- SKU desen hatasının mesajı 4–20 karakter sınırından söz etmiyor.
- Route ve parametre adındaki `categegoryId` yazım hatalıdır (`categoryId` olmalı).
- Olmayan bir kategori için endpoint `404` değil, `200` ile boş liste döner.
- `UpdateProduct` hâlâ `Product` entity'sini alır; bu kurallar güncellemede çalışmaz ve bulunamayan ürün için yine `200 OK` döner.
- `Program.cs`'e kullanılmayan `Microsoft.AspNetCore.Components.*` using'leri eklenmiş.

### Gün 10 – 23.12.2026

**Konular:** Vertical Slice mimarisi, Command ve Handler, Mediator deseni (MediatR), response DTO, Pipeline Behavior ile doğrulama, `ValidationException`'ın middleware'de `ValidationProblem`'e çevrilmesi

Konular, paradigmanın gerektirdiği desenlerle ve kodlanış sırasıyla aşağıdadır.

#### 1. Problem: büyüyen servis

Şimdiye kadar `Product` ile ilgili her yeni özellik, `IProductService` ve `ProductService`'e yeni bir metot demekti. Yıllar içinde bu arayüz ve sınıf onlarca metotla şişer; birbiriyle ilgisiz işler aynı dosyada ve aynı bağımlılıklarla yaşar.

**Vertical Slice** yaklaşımında kod teknik katmana göre değil, **özelliğe (feature)** göre bölünür. Yeni özellik, var olan bir sınıfı büyütmek yerine birkaç yeni nesnenin eklenmesidir:

```text
Eski:  yeni özellik  →  IProductService + ProductService'e yeni metot
Yeni:  yeni özellik  →  istek + handler + response (+ validator)
```

Bedeli, zamanla sınıf sayısının artmasıdır; karşılığında her sınıf tek bir iş yapar ve bir özelliği değiştirmek diğerlerini etkilemez.

#### 2. İlk dilim: Command + Handler

`Feature/Products/Commands/CreateProduct/CreateProductCommandHandler.cs` eklendi. Yalnızca ürün oluşturma işini yapar: isteği Mapster ile `Product`'a çevirir, `IUnitOfWork` ile ekleyip kaydeder. İsimdeki *Command*, veriyi değiştiren işlemi anlatır (okuyan işlemler *Query* olarak adlandırılır).

İlk adımda handler DI'a `AddScoped<CreateProductCommandHandler>()` ile kaydedilip controller'dan doğrudan `HandleAsync` ile çağrıldı. Bu çalışır, ancak controller her yeni özellik için yeni bir handler'ı constructor'a eklemek zorunda kalır.

#### 3. Mediator deseni (MediatR)

Gönderen ile işleyen arasına bir aracı konur: controller yalnızca isteği gönderir, hangi sınıfın işleyeceğini MediatR bulur.

```csharp
public record CreateProductRequest(...) : IRequest<CreateProductResponse>;

public class CreateProductCommandHandler(IUnitOfWork uow)
    : IRequestHandler<CreateProductRequest, CreateProductResponse>

// Controller
var created = await mediator.Send(productRequest);

// Program.cs
builder.Services.AddMediatR(config =>
{
    config.RegisterServicesFromAssemblyContaining<CreateProductCommandHandler>();
    config.AddOpenBehavior(typeof(ValidationBehavior<,>));
});
```

- `IRequest<TResponse>`: isteğin ne döndüreceğini bildirir.
- `IRequestHandler<TRequest, TResponse>`: o isteği işleyen tek sınıftır; assembly taramasıyla otomatik kaydedilir.
- `IMediator`: controller'ın handler'lara olan doğrudan bağımlılığını kaldırır.

Handler artık entity yerine `CreateProductResponse` (`Id`, `Name`, `Price`, `CreatedDate`) döndürür.

#### 4. Pipeline Behavior: `ValidationBehavior`

Doğrulama controller'dan çıkarıldı. Her handler'da tekrar yazmak yerine `IPipelineBehavior<TRequest, TResponse>` ile isteğin handler'a giden yoluna bir ara adım eklendi. Middleware'in HTTP isteği için yaptığını, behavior MediatR isteği için yapar.

```text
Controller → mediator.Send → ValidationBehavior → CreateProductCommandHandler
```

- İlgili tipin tüm validator'ları `IEnumerable<IValidator<TRequest>>` olarak enjekte edilir. Validator yoksa `next()` doğrudan çağrılır.
- Hatalar toplanır; en az bir hata varsa `ValidationException` fırlatılır ve handler **hiç çalışmaz**.
- Validator'lar sırayla çalıştırılır. Aynı `DbContext`'i kullanan asenkron kurallar paralel çalıştırılamaz.
- `ValidationBehavior<,>` açık generic olarak kaydedildiği için sonradan eklenecek her istek aynı doğrulamadan geçer.

#### 5. Hatanın HTTP yanıtına çevrilmesi

`ExceptionHandlingMiddleware`'e genel `catch`'ten önce `catch (ValidationException ex)` eklendi. Hatalar alan adına göre gruplanır ve `Results.ValidationProblem(errors)` ile standart `400` yanıtı döner:

```json
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Name": ["Ürün adı en az iki karakter olmalı"]
  }
}
```

**Bilinen noktalar:**

- Dikey dilim henüz tamamlanmadı: yalnızca ürün oluşturma taşındı; request, response ve validator hâlâ `Requests/` ve `Validators/` klasörlerinde. Diğer endpoint'ler `IProductService` kullanıyor; Query tarafı henüz yok (tek ürün sorgusu Gün 11'de eklendi).
- `HandleAsync`, `ProductService.AddProductAsync` ve controller'a enjekte edilen `validator` artık kullanılmıyor.
- `400` gövdesi `[{ Ozellik, Hata }]` listesinden `ValidationProblem` biçimine değişti; istemciler buna göre güncellenmeli.
- `LoggingMiddleware` ve `RequestTimingMiddleware`, `next` sonrasını `finally` içinde çalıştırmıyor. Doğrulama hatası artık exception olarak yukarı çıktığı için bu isteklerde yanıt ve süre logları (3 ve 4) yazılmıyor.
- `CreatedDate` veritabanında tutulmuyor; yanıt üretilirken `DateTime.Now` atanıyor.
- Handler aldığı `cancellationToken`'ı veri erişimi çağrılarına iletmiyor.
- MediatR 15 ticari lisanslıdır. Anahtar olmadan geliştirme ve testte çalışır ve uyarı loglar; production için lisans gerekir.

### Gün 11 – 24.12.2026

**Konular:** Query ve Query Handler (komut / sorgu ayrımı), özel exception ile `404`, kimlik doğrulama (Authentication) ve yetkilendirme (Authorization), JWT üretimi, claim kavramı, `[Authorize]`, login için vertical slice

#### 1. Okuma tarafı: Query + Handler

Gün 10'da yalnızca yazma işlemi (*Command*) taşınmıştı. Şimdi tek ürün okuma işlemi de *Query* olarak `Feature/Products/Queries/GetProduct/` altına alındı:

```csharp
public record GetProductByIdRequest(int Id) : IRequest<ProductResponse>;
public record ProductResponse(int Id, string Name, string Sku, decimal Price, int Stock, int CategoryId);

// Controller
var response = await mediator.Send(new GetProductByIdRequest(id));
```

`GetProductQueryHandler` ürünü `IUnitOfWork` üzerinden bulur ve Mapster ile `ProductResponse`'a çevirir. Entity artık doğrudan dışarı dönmez.

#### 2. `NotFoundException` → `404`

Handler HTTP'yi bilmez; bu yüzden `NotFound()` döndürmek yerine `NotFoundException` fırlatır. `ExceptionHandlingMiddleware`'e eklenen `catch (NotFoundException ex)` bunu `404` ve `{ "message": "..." }` yanıtına çevirir. Böylece controller'daki `null` kontrolü kalktı.

#### 3. Authentication ve Authorization

- **Authentication (kimlik doğrulama):** "Sen kimsin?"
- **Authorization (yetkilendirme):** "Bunu yapmaya iznin var mı?"

`Program.cs`'te servisler kaydedildi ve pipeline'a iki middleware eklendi. Sıra önemlidir: önce kimlik belirlenir, sonra yetkiye bakılır.

```csharp
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

app.UseAuthentication();
app.UseAuthorization();
```

`AddProduct` action'ı `[Authorize]` ile işaretlendi; kimliği kanıtlanmamış (anonim) istekler `401` alır.

#### 4. Kullanıcı deposu

Veritabanı yerine `InMemoryUserStore` kullanıldı (singleton, `ConcurrentDictionary`). Üç örnek kullanıcı ve `Admin` / `Customer` rolleri (`AppRoles`) tanımlıdır. `ValidateUser(email, password)` eşleşen kullanıcıyı, yoksa `null` döndürür.

#### 5. JWT üretimi (`JwtService`)

JWT üç parçadan oluşur: `header.payload.signature`. Payload şifreli değildir, yalnızca kodlanmıştır; imza ise içeriğin değiştirilmediğini gösterir.

| Alan | Değer |
|---|---|
| `iss` / `aud` | Token'ı üreten (`api.ecommerce`) ve hedef istemci (`client.ecommerce`) |
| `iat`, `nbf`, `exp` | Üretim, geçerlilik başlangıcı ve bitiş (15 dakika) |
| Claim'ler | `sub`, `email`, `role`, `birthdate`, `name` |

Token, simetrik anahtarla `HMAC-SHA256` kullanılarak imzalanır ve `AuthResponse(AccessToken, ExpiresAt)` olarak döner.

#### 6. Login dilimi

`Feature/Auth/Login/` altında istek (`LoginRequest`), validator (boş e-posta / şifre `400`) ve handler (`LogingRequestHandler`) yer alır. `AuthController` yalnızca `mediator.Send` çağırır; doğrulama Gün 10'daki `ValidationBehavior`'dan kendiliğinden geçer.

```bash
# Gün 12'den itibaren adres: /api/auth/login
curl -X POST http://localhost:5020/api/auth \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@shop.local","password":"Pass!123"}'
```

**Bilinen noktalar:**

- **Token doğrulama henüz bağlanmadı.** `AddJwtBearer()` parametresiz çağrıldığı ve yapılandırmada karşılığı olmadığı için API, kendi ürettiği token'ı da reddeder: `401`, `The signature key was not found`. `TokenValidationParameters` (issuer, audience, imza anahtarı) verilmelidir. (Gün 12'de giderildi.)
- Yanlış şifre `ArgumentException` fırlatır ve `500` döner; `401` olmalıdır.
- İmza anahtarı koda gömülüdür (user-secrets ya da ortam değişkeni kullanılmalı); şifreler düz metin tutulur (hash'lenmelidir).
- Rol ve `birthdate` claim'leri token'a yazılıyor ama henüz hiçbir yetki kuralında kullanılmıyor. (Gün 12'de giderildi.)
- `NotFoundException` handler dosyasının içindedir; `Application/Exceptions` gibi ayrı bir yere taşınmalı.
- `404` durumunda da `LoggingMiddleware` ve `RequestTimingMiddleware`'in yanıt logları yazılmaz (Gün 10'daki `finally` notu).
- `ProductService.GetProductAsync` artık controller'dan çağrılmıyor.
- `ECommerce.Api.http` dosyasında login ve token'lı istek örneği yok. (Gün 12'de giderildi.)

### Gün 12 – 25.12.2026

**Konular:** Token doğrulama ayarları, kullanıcı kaydı (register), rol tabanlı yetkilendirme, OpenAPI transformer'ları ile Scalar'da Bearer desteği, policy tabanlı yetkilendirme (Requirement / Handler), `TimeProvider`, `MapInboundClaims`

#### 1. Token doğrulama

Gün 11'de API kendi ürettiği token'ı reddediyordu. `AddJwtBearer` içine `TokenValidationParameters` verildi:

| Ayar | Kontrol ettiği |
|---|---|
| `ValidIssuer`, `ValidAudience` | Token'ı kimin, kimin için ürettiği |
| `IssuerSigningKey`, `ValidAlgorithms` | İmza ve imza algoritması (`HMAC-SHA256`) |
| `ValidateLifetime` | Süresinin dolup dolmadığı |
| `NameClaimType`, `RoleClaimType` | Kullanıcı adı ve rolün hangi claim'den okunacağı |

#### 2. Kullanıcı kaydı (register dilimi)

`Feature/Auth/Register/` altına `RegisterUserRequest`, `RegisterUserRequestValidator` ve `RegisterUserCommandHandler` eklendi. Handler kullanıcıyı her zaman `Customer` rolüyle oluşturur ve doğrudan token döndürür; yanıt `201 Created`'dır. Validator e-posta biçimini ve doğum tarihinin gelecekte olmamasını kontrol eder. `AuthController` adresleri `POST /api/auth/login` ve `POST /api/auth/register` oldu.

```bash
curl -X POST http://localhost:5020/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"ali@shop.local","password":"Pass!123","fullName":"Ali Veli","birthDate":"2000-05-20"}'
```

#### 3. Rol tabanlı yetkilendirme

`AddProduct` artık `[Authorize(Roles = AppRoles.Admin)]` ile korunur. Token'daki `role` claim'i dizi yerine tek değer (`user.Roles[0]`) olarak yazılır; birden fazla rolü olan kullanıcının yalnızca ilk rolü token'a girer.

- `401 Unauthorized`: kimlik doğrulanamadı (token yok ya da geçersiz).
- `403 Forbidden`: kimlik belli, ama yetki yetersiz.

`ProductsController` üzerinde yorum satırındaki `[Authorize]` ve `[AllowAnonymous]`, tüm controller'ı kapatıp tek bir action'ı açma örneğidir.

`.http` dosyasına admin ile login olup dönen token'ı ürün ekleme isteğinde kullanan örnek eklendi.

#### 4. Scalar'da Bearer token

`OpenApi/BearerSecuritySchemeTransformer.cs` içinde iki transformer vardır:

- `BearerSecuritySchemeTransformer` (`IOpenApiDocumentTransformer`): belgeye `Bearer` güvenlik şemasını ekler.
- `AuthorizeOperationTransformer` (`IOpenApiOperationTransformer`): yalnızca `[Authorize]` taşıyan (ve `[AllowAnonymous]` olmayan) endpoint'leri bu şemayla işaretler.

Scalar'da `AddPreferredSecuritySchemes` ile Bearer seçili gelir (tema `Moon`); token arayüzden girilip korumalı endpoint'ler denenebilir.

#### 5. Policy tabanlı yetkilendirme

Rol yetmediğinde (ör. "18 yaşından büyük olmalı") kural bir **policy** olarak yazılır:

| Parça | Görevi |
|---|---|
| `MinimumAgeRequirement` | Kuralın verisini tutar (`MinimumAge`) |
| `MinimumAgeHandler` | `birthdate` claim'inden yaşı hesaplayıp karar verir |
| `AddPolicy("MinimumAge18", ...)` | Kimlik doğrulama şartını ve requirement'ı birleştirir |
| `[Authorize(Policy = "MinimumAge18")]` | Kuralı `OrdersController.CreateOrder`'a uygular |

```csharp
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IAuthorizationHandler, MinimumAgeHandler>();
```

Handler tarihi `DateTime.Now` yerine `TimeProvider`'dan alır; testte sabit bir "bugün" verilebilir.

#### 6. `MapInboundClaims = false`

JwtBearer varsayılan olarak bazı kısa claim adlarını uzun .NET adlarına çevirir (`role` → `ClaimTypes.Role`, `birthdate` → `ClaimTypes.DateOfBirth`). Bu durumda `RoleClaimType = "role"` ve `FindFirst("birthdate")` eşleşmez; geçerli token ile `403` alınır. `bearer.MapInboundClaims = false` claim adlarını token'daki haliyle bırakır.

**Bilinen noktalar:**

- **Yaş kontrolü hatalı.** (Gün 13'te giderildi.) `MinimumAgeHandler`'da `calculateAge(...) > requirement.MinimumAge` ifadesi `>=`, `calculateAge` içindeki `birthDate.AddYears(age) >= today` ifadesi ise `>` olmalıdır. Bu haliyle kullanıcı ancak 19. doğum gününün ertesi günü sipariş verebilir.
- Register aynı e-postanın tekrar kaydedilmesini engellemez; `password` ve `fullName` için kural yoktur (boş şifre kabul edilir).
- `InMemoryUserStore.Add` içindeki `Max + 1` ile `Id` üretimi eşzamanlı isteklerde güvenli değildir. Kayıtlar uygulama yeniden başlayınca silinir.
- `PUT` ve `DELETE /api/products/{id}` hâlâ yetkisiz erişime açıktır.
- Yanlış şifre hâlâ `500` döner (`401` olmalı); imza anahtarı koda gömülü, şifreler düz metindir.

### Gün 13 – 28.12.2026

**Konular:** Yaş kontrolü düzeltmesi (sınır değerleri), ProblemDetails ile merkezi hata yönetimi, Serilog ile yapılandırılmış loglama, istek loglama, Seq ve Docker Compose tabanlı Dev Container

#### 1. Sınır değeri hatası: `MinimumAgeHandler`

Gün 12'deki policy, kullanıcıyı ancak 19. doğum gününün ertesi günü kabul ediyordu. İki karşılaştırma düzeltildi:

| İfade | Eski | Yeni | Anlamı |
|---|---|---|---|
| `calculateAge(...) ? MinimumAge` | `>` | `>=` | Tam 18 yaşındaki de geçer |
| `birthDate.AddYears(age) ? today` | `>=` | `>` | Doğum gününde yaş dolmuş sayılır |

Yetki kurallarında sınır değerleri (tam 18, doğum gününün kendisi) ayrıca test edilmelidir.

#### 2. Hata yanıtlarında standart: ProblemDetails

`ExceptionHandlingMiddleware`'deki ayrı `catch` blokları tek `catch` ve `WriteProblemAsync` metodundaki tip eşlemeli `switch` ile değiştirildi:

| Exception | Status | Yanıt | Log seviyesi |
|---|---|---|---|
| `ValidationException` | 400 | `ValidationProblem` (`errors`, `traceId`, `instance`) | Warning |
| `NotFoundException` | 404 | `{ "message": "..." }` | Warning |
| Diğerleri | 500 | `ProblemDetails` | Error |

- **ProblemDetails** (RFC 9457), HTTP hata gövdesi için standart biçimdir: `type`, `title`, `status`, `detail`, `instance`.
- **`traceId`:** yanıta eklenir; kullanıcının bildirdiği hata, loglardaki kayıtla bu değer üzerinden eşleştirilir.
- **`detail`** yalnızca Development ortamında doldurulur. Exception tipi ve mesajı production'da dışarıya sızdırılmaz; bunun için middleware'e `IWebHostEnvironment` enjekte edildi.
- Yanıt yazılmaya başlamışsa (`Response.HasStarted`) exception yeniden fırlatılır.

#### 3. Serilog ile yapılandırılmış loglama

`ECommerce.Api` projesine `Serilog.AspNetCore` ve `Serilog.Sinks.Seq` paketleri eklendi.

- **Bootstrap logger:** `CreateBootstrapLogger()` ile uygulama henüz kurulurken de log yazılabilir; host hazır olunca asıl yapılandırma devreye girer.
- **`builder.Host.UseSerilog(...)`:** varsayılan loglama altyapısının yerine geçer. Mevcut `ILogger<T>` kodları değişmeden çalışır. Ayarlar `ReadFrom.Configuration` ile `appsettings*.json`'dan, bağımlılıklar `ReadFrom.Services` ile DI'dan okunur.
- **Seviyeler:** varsayılan `Information`; `Microsoft` ve `System` için `Warning`. `appsettings.Development.json` EF Core SQL komutlarını (`Database.Command`) `Information` ile açar.
- **Sink (logun yazıldığı hedef):** Console (özel `outputTemplate`), File (`logs/ecommerce-.log`, günlük dosya, son 7 dosya saklanır) ve Seq (`http://localhost:5341`).
- **Zenginleştirme (enrichment):** her kayda `Application = ECommerce.Api` özelliği eklenir; `Enrich.FromLogContext()` akış içinde eklenen özellikleri de kayda taşır.
- **Yapılandırılmış log:** `{Method} {Path}` gibi yer tutucular metne gömülmekle kalmaz, ayrı alanlar olarak saklanır ve Seq'te bu alanlarla sorgulanır (ör. `Path = '/api/products'`). Bu yüzden `$"..."` yerine mesaj şablonu kullanılmalıdır.

#### 4. İstek loglama: `UseSerilogRequestLogging`

Kendi yazdığımız `LoggingMiddleware` devre dışı bırakıldı (yorum satırı). Yerine istek başına tek satırda metot, path, status code ve süreyi yazan hazır middleware geldi. `EnrichDiagnosticContext` ile token'daki `sub` claim'i `UserId` olarak kayda eklenir:

```csharp
app.UseSerilogRequestLogging(option =>
    option.EnrichDiagnosticContext = (diagnosticContext, httpContext)
        => diagnosticContext.Set("UserId", httpContext.User.FindFirst("sub")?.Value));
```

Exception durumunda da kayıt yazıldığı için Gün 10'daki "hata alan isteklerin yanıt logu yazılmıyor" sorunu istek logu için giderildi. `RequestTimingMiddleware`'de ise aynı eksik sürüyor.

#### 5. Seq ve Docker Compose

Dev Container tek imajdan Docker Compose yapısına geçirildi (`.devcontainer/docker-compose.yml`):

| Servis | Görevi |
|---|---|
| `app` | .NET 10 SDK; kodun derlenip çalıştığı container |
| `seq` | `datalust/seq`; logları toplar, arama ve filtreleme arayüzü sunar |

- `network_mode: service:app` ile iki container aynı ağı paylaşır; uygulama Seq'e `localhost:5341` ile ulaşır.
- Seq arayüzü host'ta `http://localhost:5341` adresindedir (yalnızca `127.0.0.1`).
- Seq verisi ve NuGet önbelleği named volume'lerde tutulur; container yeniden oluşturulunca silinmez.
- Arayüz parolasızdır (`SEQ_FIRSTRUN_NOAUTHENTICATION`). Bu yalnızca eğitim / yerel kullanım içindir.

**Bilinen noktalar:**

- **İstek logu 400 ve 404'ü 500 olarak yazıyor.** `UseSerilogRequestLogging`, `ExceptionHandlingMiddleware`'den sonra eklendiği için exception'ı yanıta çevrilmeden önce görür. İstemci doğru status code'u alır, ancak logda `responded 500` ve `ERR` görünür.
- 500 durumundaki `LogError` çağrısına `ex` verilmez; stack trace bu kayıtta yoktur (yalnızca istek logu kaydında bulunur).
- `404` yanıtı hâlâ ProblemDetails değil ve `traceId` içermiyor.
- `LogWarning(notFound.Message)` mesajı şablon olarak kullanır; `LogWarning("{Message}", ...)` biçimi tercih edilmelidir.
- `Program.cs`'teki `$"Varsayılan para birimi: ..."` logu yapılandırılmış değildir ve `Curency` yazım hatası sürüyor.
- Kapanışta tamponda kalan loglar için `Log.CloseAndFlush()` çağrısı eklenmemiştir.
- `ExceptionHandlingMiddleware.cs`'te gereksiz `using Microsoft.CodeAnalysis;` satırı var.

### Gün 14 – 29.12.2026

**Konular:** Unit test (xUnit), Arrange-Act-Assert, FluentAssertions, TDD döngüsü, Moq ile bağımlılıkları taklit etme, integration test (`WebApplicationFactory`)

#### 1. Test projesi

`ECommerce.Tests` projesi oluşturulup `ECommerce.slnx`'e eklendi.

| Paket | Görevi |
|---|---|
| `xunit`, `xunit.runner.visualstudio`, `Microsoft.NET.Test.Sdk` | Testleri yazmak ve çalıştırmak |
| `FluentAssertions` | Beklentileri okunur biçimde yazmak (`total.Should().Be(950m)`) |
| `Moq` | Arayüzlerin sahte (mock) kopyalarını üretmek |
| `Microsoft.AspNetCore.Mvc.Testing` | API'yi test içinde ayağa kaldırmak |
| `coverlet.collector` | Kod kapsamı (coverage) toplamak |

- **`[Fact]`** tek senaryolu test metodunu işaretler; aynı testi farklı verilerle çalıştırmak için **`[Theory]` + `[InlineData]`** kullanılır.
- **Test adı** senaryoyu ve beklentiyi anlatır: `Adet_10_dan_az_ise_CalcTotal_Indirim_Uygulamaz`.
- **Arrange – Act – Assert:** hazırlık, eylem ve beklenti bölümleri ayrılır.

#### 2. TDD ile indirim kuralı: `Order.CalculateTotal()`

Kural: siparişteki **toplam adet** 10 veya daha fazlaysa %5 indirim uygulanır. Kod testlerin yönlendirmesiyle adım adım yazıldı:

1. **Kırmızı:** "10 adette 950 döner" testi yazıldı; o anki kod indirim bilmediği için test geçmez.
2. **En kısa yoldan yeşil:** metot yalnızca `return 950;` yaptı.
3. **Yeni test:** "5 adette 500 döner" testi sabit değerin yetmediğini gösterdi.
4. **Gerçek çözüm:** toplam adet ve tutar kalemlerden hesaplandı.
5. **Sınır durumu:** farklı ürünlerden 6 + 4 adet de indirim alır (`760`).

#### 3. Mock ile servis ve handler testi

`ProductService` ve `CreateProductCommandHandler` veritabanına değil `IUnitOfWork` arayüzüne bağımlıdır (DIP, Gün 4 ve 6). Bu sayede testte veritabanı yerine `Mock<IUnitOfWork>` verilebilir:

```csharp
_uow.Setup(u => u.ProductRepository).Returns(_products.Object);
_products.Setup(p => p.GetByIdAsync(36)).ReturnsAsync((Product?)null);
```

- **SUT (System Under Test):** test edilen nesne; `CreateSut()` metodu ile kurulur.
- `ProductService.GetProductAsync` artık ürün bulunamazsa `NotFoundException` fırlatır. Test bunu `ThrowAsync<NotFoundException>().WithMessage("*36*")` ile doğrular. (`GET /api/products/{id}` bu metodu değil MediatR handler'ını kullanır.)
- Handler testi, sonucun entity değil `CreateProductResponse` DTO'su olduğunu doğrular.

#### 4. Integration testleri

Unit test tek bir sınıfı yalıtır; integration test isteği gerçek pipeline'dan (middleware, kimlik doğrulama, yetkilendirme, MediatR, EF Core) geçirir.

- **`ApiFactory : WebApplicationFactory<Program>`:** API'yi ağ portu açmadan bellekte çalıştırır.
- **Ayrı veritabanı:** `UseSetting("ConnectionStrings:Default", ...)` ile geçici bir SQLite dosyası verilir; migration ve seed gerçekten çalışır, `ecommerce.db` değişmez. EF InMemory kullanılmadı, çünkü seeder `MigrateAsync` çağırır.
- **Ortam:** `Development` (migration, seed ve OpenAPI yalnızca bu ortamda açık).
- **Paylaşılan host:** `[Collection]` ile tüm integration testleri tek `ApiFactory` kullanır. Statik bootstrap logger ikinci bir host'ta dondurulamaz.
- **Gerçek token:** testler `register` / `login` endpoint'lerinden aldıkları JWT ile istek atar.
- **Kapsam:** 12 endpoint ile OpenAPI ve Scalar; başarılı ve hatalı senaryolar (`200`, `201`, `204`, `400`, `401`, `403`, `404`, `500`). OpenAPI'deki endpoint listesini karşılaştıran test, yeni bir endpoint eklendiğinde kırılarak testinin yazılmasını hatırlatır.

**Bilinen noktalar:**

Integration testleri aşağıdaki sorunları ortaya çıkardı. Sorunlar düzeltilmedi; testler mevcut davranışı doğrular ve adlarında `BilinenSorun` geçer.

| Sorun | Şimdi | Beklenen |
|---|---|---|
| `PUT /api/products/{id}` token istemiyor | `200` | `401` |
| `DELETE /api/products/{id}` token istemiyor | `204` | `401` |
| `PUT` doğrulama çalıştırmıyor (negatif fiyat) | `200` | `400` |
| Login'de yanlış parola | `500` | `401` |
| Olmayan ürünü `PUT` ile güncelleme | `204` | `404` |
| Aynı e-postayla ikinci kayıt | `201` | `400` veya `409` |

Unit testlerle ilgili:

- `UnitTest1.cs` şablondan kalan boş testtir.
- `ProductServiceTests` içindeki `Mock<IMapper>` kullanılmıyor.
- Handler testi yalnızca dönen tipi kontrol eder; `AddAsync` ve `SaveChangesAsync` çağrıları `Verify` ile doğrulanmıyor.
- İndirim eşiği ve oranı metot içinde sabit yazılıdır.
