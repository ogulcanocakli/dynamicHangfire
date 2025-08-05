# Dynamic Hangfire API - Örnek İstekler

Bu dosya API endpoint'lerini test etmek için örnek istekler içerir.

**Veritabanı**: MySQL 8.0
- Host: localhost
- Database: hangfire
- User: root
- Password: 123456
- Connection String: `Server=localhost;Database=hangfire;Uid=root;Pwd=123456;AllowPublicKeyRetrieval=true;UseSSL=false;Allow User Variables=true`

## 1. Arka Plan İşi Oluşturma (E-posta Gönderme)

```http
POST /api/jobs/background
Content-Type: application/json

{
  "jobName": "Hoşgeldin E-postası",
  "jobType": "email",
  "parameters": {
    "to": "kullanici@ornek.com",
    "subject": "Hesabınız Oluşturuldu",
    "body": "Merhaba! Hesabınız başarıyla oluşturuldu."
  }
}
```

## 2. Zamanlanmış İş Oluşturma (Veri Dışa Aktarma)

```http
POST /api/jobs/scheduled
Content-Type: application/json

{
  "jobName": "Aylık Veri Raporu",
  "jobType": "dataexport",
  "scheduledTime": "2025-08-02T10:00:00Z",
  "parameters": {
    "tableName": "Users",
    "format": "xlsx"
  }
}
```

## 3. Yinelenen İş Oluşturma (Rapor Oluşturma)

```http
POST /api/jobs/recurring
Content-Type: application/json

{
  "jobName": "Günlük Satış Raporu",
  "jobType": "reportgeneration",
  "cronExpression": "0 9 * * *",
  "parameters": {
    "reportType": "sales",
    "startDate": "2025-08-01",
    "endDate": "2025-08-01"
  }
}
```

## 4. Tüm İşleri Listeleme

```http
GET /api/jobs
```

## 5. SMS Gönderme İşi (Yeni Job Type)

```http
POST /api/jobs/background
Content-Type: application/json

{
  "jobName": "Doğrulama SMS'i",
  "jobType": "sms",
  "parameters": {
    "phoneNumber": "+905551234567",
    "message": "Doğrulama kodunuz: 123456. 5 dakika içinde geçerlidir."
  }
}
```

## 6. Zamanlanmış SMS İşi

```http
POST /api/jobs/scheduled
Content-Type: application/json

{
  "jobName": "Hatırlatma SMS'i",
  "jobType": "sms",
  "scheduledTime": "2025-08-02T14:30:00Z",
  "parameters": {
    "phoneNumber": "+905551234567",
    "message": "Randevunuz yarın saat 15:00'da. Lütfen zamanında gelin."
  }
}
```

## 7. Belirli Bir İşi Getirme

```http
GET /api/jobs/{jobId}
```

## 8. İş Silme

```http
DELETE /api/jobs/{jobId}
```

## Cron Expression Örnekleri

- `0 9 * * *` - Her gün saat 09:00'da
- `0 */2 * * *` - Her 2 saatte bir
- `0 0 1 * *` - Her ayın 1'inde gece yarısı
- `0 9 * * 1` - Her Pazartesi saat 09:00'da
- `0 0 * * 0` - Her Pazar gece yarısı

## Dashboard

Hangfire Dashboard'a erişmek için: `https://localhost:5001/hangfire`

## Health Check

```http
GET /health
```

## Swagger/OpenAPI

API dokümantasyonu için: `https://localhost:5001/` (Development modunda)
