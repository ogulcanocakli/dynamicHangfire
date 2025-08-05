# .NET 9 Runtime görüntüsünü kullan
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# .NET 9 SDK görüntüsünü kullan
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Proje dosyalarını kopyala
COPY ["src/DynamicHangfire.Api/DynamicHangfire.Api.csproj", "src/DynamicHangfire.Api/"]
COPY ["src/DynamicHangfire.Infrastructure/DynamicHangfire.Infrastructure.csproj", "src/DynamicHangfire.Infrastructure/"]
COPY ["src/DynamicHangfire.Core/DynamicHangfire.Core.csproj", "src/DynamicHangfire.Core/"]

# NuGet paketlerini geri yükle
RUN dotnet restore "src/DynamicHangfire.Api/DynamicHangfire.Api.csproj"

# Kaynak kodunu kopyala
COPY . .

# Uygulamayı derle
WORKDIR "/src/src/DynamicHangfire.Api"
RUN dotnet build "DynamicHangfire.Api.csproj" -c Release -o /app/build

# Uygulamayı yayınla
FROM build AS publish
RUN dotnet publish "DynamicHangfire.Api.csproj" -c Release -o /app/publish

# Son görüntüyü oluştur
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Giriş noktası
ENTRYPOINT ["dotnet", "DynamicHangfire.Api.dll"]
