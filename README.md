# DynamicHangfire

.NET 9 ile oluşturulmuş temiz mimari prensiplerine uygun Hangfire arka plan iş yönetim sistemi.

## Özellikler

- ✅ .NET 9 desteği
- ✅ Temiz mimari (Clean Architecture)
- ✅ Hangfire ile arka plan iş yönetimi
- ✅ MySQL 8.0 veritabanı desteği
- ✅ RESTful API endpoints
- ✅ Swagger/OpenAPI dokümantasyonu
- ✅ Dependency Injection
- ✅ Logging yapısı

## Proje Yapısı

```
src/
├── DynamicHangfire.Api/          # API katmanı
├── DynamicHangfire.Core/         # İş mantığı ve domain modelleri
└── DynamicHangfire.Infrastructure/ # Veri erişimi ve dış servisler
```

## Başlangıç

### Gereksinimler

- .NET 9 SDK
- MySQL 8.0 (localhost)
  - Host: localhost
  - Database: hangfire
  - User: root
  - Password: 123456

### Kurulum

1. Projeyi klonlayın
2. MySQL veritabanınızın çalıştığından emin olun
3. Bağlantı dizesini `appsettings.json` dosyasında kontrol edin
4. Uygulamayı çalıştırın:

```bash
dotnet run --project src/DynamicHangfire.Api
```

4. Hangfire Dashboard'ına erişin: `https://localhost:5001/hangfire`

## API Endpoints

- `GET /api/jobs` - Tüm işleri listele
- `POST /api/jobs/background` - Arka plan işi oluştur
- `POST /api/jobs/scheduled` - Zamanlanmış iş oluştur
- `POST /api/jobs/recurring` - Yinelenen iş oluştur

## Lisans

MIT License
