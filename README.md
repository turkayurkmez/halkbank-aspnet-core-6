# Halkbank ASP.NET Core – Grup 6 (ECommerce Demo)

Bu proje, ASP.NET Core eğitimi sırasında geliştirilen bir **demo e-ticaret API** uygulamasıdır.

Her gün commit'lenen konular analiz edilir ve aşağıda ilgili günün başlığı altında açıklanarak bu dosya güncellenir.

## Teknolojiler

- .NET 10 (`net10.0`) / ASP.NET Core Web API
- Controller tabanlı API + Minimal API endpoint'leri
- Dev Container (`.devcontainer`)

## Proje Yapısı

```text
ECommerce.slnx          # Solution dosyası
ECommerce.Api/          # Web API projesi
  Program.cs            # Uygulama başlangıcı, middleware pipeline
  appsettings*.json     # Yapılandırma
  Properties/launchSettings.json
  ECommerce.Api.http    # Hızlı endpoint test dosyası
```

## Çalıştırma

```bash
dotnet run --project ECommerce.Api
```

Test için: `GET /ping` → `{ "message": "Uygulama ayakta!" }`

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
