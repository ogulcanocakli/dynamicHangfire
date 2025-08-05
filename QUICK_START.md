# Hızlı Test Kılavuzu

## 1. MySQL Hazırlığı (En Basit Yöntem - Docker)
```cmd
# MySQL container'ını başlatın
docker run --name mysql-hangfire -e MYSQL_ROOT_PASSWORD=123456 -e MYSQL_DATABASE=hangfire -p 3306:3306 -d mysql:8.0

# Container'ın çalıştığını kontrol edin
docker ps
```

## 2. Uygulamayı Çalıştırın
```cmd
cd c:\Project\dynamicHangfire\src\DynamicHangfire.Api

# İlk çalıştırmadan önce veritabanı tablolarını oluşturun
dotnet ef migrations add InitialCreate
dotnet ef database update

# Uygulamayı çalıştırın
dotnet run
```

## 3. Test Edin
Uygulama başladığında şu URL'leri ziyaret edin:
- **Swagger UI**: http://localhost:5000
- **Hangfire Dashboard**: http://localhost:5000/hangfire
- **Health Check**: http://localhost:5000/health

## 4. API Test Örneği
Swagger UI'da veya Postman'de test yapın:

```json
POST http://localhost:5000/api/jobs/background
Content-Type: application/json

{
  "jobName": "Test E-postası",
  "jobType": "email",
  "parameters": {
    "to": "test@example.com",
    "subject": "Test Mesajı",
    "body": "Bu bir test mesajıdır."
  }
}
```

## Beklenen Sonuç
- ✅ API çalışır ve iş oluşturulur
- ✅ Hangfire Dashboard'da işi görebilirsiniz
- ✅ İş 2 saniye içinde tamamlanır (simülasyon)

## Sorun Yaşıyorsanız

### 1. "Table 'hangfire.Jobs' doesn't exist" Hatası
Bu hata migration'ların çalıştırılmamış olmasından kaynaklanır:
```cmd
cd c:\Project\dynamicHangfire\src\DynamicHangfire.Api
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 2. Diğer Sorunlar
1. MySQL container'ının çalıştığını kontrol edin: `docker ps`
2. Konsol loglarını kontrol edin
3. MYSQL_SETUP.md dosyasındaki sorun giderme bölümüne bakın
