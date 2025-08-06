using DynamicHangfire.Infrastructure.Data;
using DynamicHangfire.Infrastructure.Extensions;
using DynamicHangfire.Api.Services;
using Hangfire;
using Hangfire.Dashboard;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Serilog konfigürasyonu
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { 
        Title = "Dynamic Hangfire API", 
        Version = "v1",
        Description = ".NET 9 ile oluşturulmuş Hangfire arka plan iş yönetim sistemi"
    });
    
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

// Infrastructure services
builder.Services.AddInfrastructure(builder.Configuration);

// Test service
builder.Services.AddScoped<DatabaseTestService>();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Dynamic Hangfire API V1");
        c.RoutePrefix = string.Empty; // Swagger'ı root'ta aç
    });
}

// Database migration ve test
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var testService = scope.ServiceProvider.GetRequiredService<DatabaseTestService>();
    
    try
    {
        Log.Information("Veritabanı bağlantısı test ediliyor...");
        var canConnect = await testService.TestDatabaseConnectionAsync();
        
        if (!canConnect)
        {
            Log.Error("Veritabanı bağlantısı başarısız!");
            return;
        }

        Log.Information("Migration'lar uygulanıyor...");
        await context.Database.MigrateAsync();
        Log.Information("Veritabanı migration'ları başarıyla uygulandı");

        // Jobs tablosunu test et
        var jobsTableWorking = await testService.TestJobsTableAsync();
        if (jobsTableWorking)
        {
            Log.Information("Jobs tablosu başarıyla çalışıyor!");
        }
        else
        {
            Log.Warning("Jobs tablosu ile ilgili sorun var!");
        }
    }
    catch (Exception ex)
    {
        Log.Error(ex, "Veritabanı migration'ları uygulanırken hata oluştu");
    }
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();

// Hangfire Dashboard
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new AllowAllAuthorizationFilter() },
    DashboardTitle = "Dynamic Hangfire Dashboard"
});

app.UseAuthorization();

app.MapControllers();

// Health check endpoint
app.MapGet("/health", () => new { Status = "Healthy", Timestamp = DateTime.UtcNow });

// Database test endpoint
app.MapGet("/test/database", async (DatabaseTestService testService) => 
{
    var canConnect = await testService.TestDatabaseConnectionAsync();
    var jobsTableWorking = await testService.TestJobsTableAsync();
    
    return new { 
        DatabaseConnection = canConnect, 
        JobsTableWorking = jobsTableWorking,
        Timestamp = DateTime.UtcNow 
    };
});

// Test job creation endpoint
app.MapPost("/test/job", async (DatabaseTestService testService) => 
{
    try
    {
        var job = await testService.CreateTestJobAsync();
        return Results.Ok(new { Success = true, JobId = job.Id, Message = "Test job created successfully" });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { Success = false, Error = ex.Message });
    }
});

Log.Information("Dynamic Hangfire API başlatılıyor...");

app.Run();

// Hangfire Dashboard için basit yetkilendirme filtresi
public class AllowAllAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        return true; // Production'da güvenlik kontrolü ekleyin
    }
}
