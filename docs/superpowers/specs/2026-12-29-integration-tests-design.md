# ECommerce.Api integration testleri (kısa tasarım)

**Amaç:** Uygulama test ortamında uçtan uca ayağa kalksın, tüm endpoint'ler HTTP üzerinden test edilsin.

**Hedefler**
- 12 endpoint: `GET /ping`; `POST /api/auth/login`, `/register`; `POST /api/orders`;
  `GET|POST /api/products`; `GET|PUT|DELETE /api/products/{id}`; `GET /api/products/categories/{id}`;
  `GET /api/shop`, `/api/shop/hata`. Ek olarak OpenAPI ve Scalar.
- Her endpoint için başarılı ve hatalı senaryolar.

**Hedef olmayanlar:** Üretim kodunu değiştirmek, bulunan sorunları düzeltmek.

**Kısıtlar:** Testler devcontainer'da koşar. Git'te izlenen `ecommerce.db` dosyasına dokunulmaz.

**Yaklaşımlar**
1. `WebApplicationFactory<Program>` + geçici SQLite dosyası (**seçildi**): gerçek pipeline, migration ve seed.
2. EF InMemory: seeder `MigrateAsync` çağırdığı için uymuyor; ilişkisel davranışı da göstermez.
3. Kestrel + gerçek portta ayrı süreç: daha yavaş ve kırılgan, ek kazancı yok.

**Kararlar**
- Ortam `Development` (migration, seed ve OpenAPI yalnızca bu ortamda açık).
- Token'lar gerçek `register`/`login` endpoint'lerinden alınır.
- Bilinen sorunlar için testler **mevcut davranışı** doğrular ve "bilinen sorun" olarak işaretlenir (onaylandı).
