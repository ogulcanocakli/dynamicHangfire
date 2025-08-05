# MySQL Kurulum Talimatları

## Windows için MySQL Kurulumu

1. **MySQL Community Server İndirin:**
   - https://dev.mysql.com/downloads/mysql/ adresine gidin
   - Windows (x86, 64-bit), ZIP Archive seçeneğini indirin

2. **MySQL'i Kurun:**
   ```cmd
   # MySQL servisini başlatın
   net start mysql80
   
   # MySQL komut satırına bağlanın
   mysql -u root -p
   ```

3. **Hangfire veritabanını oluşturun:**
   ```sql
   CREATE DATABASE hangfire CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
   
   -- Root kullanıcısının şifresini ayarlayın (eğer henüz ayarlanmamışsa)
   ALTER USER 'root'@'localhost' IDENTIFIED BY '123456';
   
   -- Değişiklikleri uygulayın
   FLUSH PRIVILEGES;
   ```

4. **Uygulamayı çalıştırın:**
   ```cmd
   cd c:\Project\dynamicHangfire\src\DynamicHangfire.Api
   dotnet run
   ```

## Docker ile MySQL Kullanımı

Alternatif olarak Docker kullanabilirsiniz:

```cmd
# MySQL container'ını çalıştırın
docker run --name mysql-hangfire -e MYSQL_ROOT_PASSWORD=123456 -e MYSQL_DATABASE=hangfire -p 3306:3306 -d mysql:8.0

# Uygulamayı çalıştırın
cd c:\Project\dynamicHangfire\src\DynamicHangfire.Api
dotnet run
```

## Bağlantı Testi

Uygulama başladıktan sonra:
- Swagger UI: http://localhost:5000 (HTTP) veya https://localhost:5001 (HTTPS)
- Hangfire Dashboard: http://localhost:5000/hangfire
- Health Check: http://localhost:5000/health

## Sorun Giderme

Eğer MySQL bağlantı hatası alıyorsanız:

1. MySQL servisinin çalıştığını kontrol edin
2. Kullanıcı adı/şifre kombinasyonunu doğrulayın
3. `hangfire` veritabanının var olduğunu kontrol edin
4. Firewall ayarlarını kontrol edin (3306 portuna erişim)

### Sık Karşılaşılan Hatalar:

**Hangfire Dashboard User Variables Hatası:**
```
MySqlConnector.MySqlException: Parameter '@rownum' must be defined. To use this as a variable, set 'Allow User Variables=true' in the connection string.
```
**Çözüm:** Connection string'e `Allow User Variables=true` parametresi eklenmelidir:
```
Server=localhost;Database=hangfire;Uid=root;Pwd=123456;AllowPublicKeyRetrieval=true;UseSSL=false;Allow User Variables=true
```

**Table 'hangfire.Jobs' doesn't exist Hatası:**
```
MySqlConnector.MySqlException: Table 'hangfire.Jobs' doesn't exist
```
**Çözüm:** Entity Framework migration'ları çalıştırılmamış. Şu komutları çalıştırın:
```cmd
cd c:\Project\dynamicHangfire\src\DynamicHangfire.Api
dotnet ef migrations add InitialCreate
dotnet ef database update
```

**QueuePollInterval Hatası:**
```
System.ArgumentException: 'The QueuePollInterval property value should be positive. Given: 00:00:00.'
```
**Çözüm:** MySQL storage için `QueuePollInterval` değeri pozitif olmalıdır. Kod içinde `TimeSpan.FromSeconds(15)` olarak ayarlanmıştır.

**Bağlantı Hatası:**
```
MySql.Data.MySqlClient.MySqlException: Unable to connect to any of the specified MySQL hosts.
```
**Çözüm:** MySQL servisinin çalıştığından ve connection string'in doğru olduğundan emin olun.
