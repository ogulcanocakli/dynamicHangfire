@echo off
echo ===== Dynamic Hangfire Debug Script =====
echo.

echo 1. MySQL Container durumunu kontrol ediliyor...
docker ps | findstr mysql-hangfire
if %errorlevel% neq 0 (
    echo MySQL container calisiyor degil. Baslatiliyor...
    docker run --name mysql-hangfire -e MYSQL_ROOT_PASSWORD=123456 -e MYSQL_DATABASE=hangfire -p 3306:3306 -d mysql:8.0
    echo 10 saniye bekleniyor...
    timeout /t 10 /nobreak > nul
) else (
    echo MySQL container zaten calisiyor.
)

echo.
echo 2. EF Tools kontrol ediliyor...
dotnet ef --version
if %errorlevel% neq 0 (
    echo EF Tools yukleniyor...
    dotnet tool install --global dotnet-ef
)

echo.
echo 3. Proje klasorune geciliyor...
cd /d "c:\Project\dynamicHangfire\src\DynamicHangfire.Api"

echo.
echo 4. Veritabani tablolari olusturuluyor...
echo MySQL'e baglanip tabloları olusturuyor...
docker exec -i mysql-hangfire mysql -uroot -p123456 hangfire < create_tables.sql
if %errorlevel% neq 0 (
    echo Migration dosyalari ile deneniyor...
    dotnet ef migrations add InitialCreate --force
    dotnet ef database update
)

echo.
echo 5. Uygulama baslatiliyor...
echo Swagger UI: http://localhost:5000
echo Hangfire Dashboard: http://localhost:5000/hangfire
echo.
dotnet run

pause
