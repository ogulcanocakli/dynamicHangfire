using DynamicHangfire.Core.Entities;
using DynamicHangfire.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DynamicHangfire.Api.Services;

public class DatabaseTestService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DatabaseTestService> _logger;

    public DatabaseTestService(ApplicationDbContext context, ILogger<DatabaseTestService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<bool> TestDatabaseConnectionAsync()
    {
        try
        {
            _logger.LogInformation("Veritabanı bağlantısı test ediliyor...");
            var canConnect = await _context.Database.CanConnectAsync();
            _logger.LogInformation("Veritabanı bağlantısı: {CanConnect}", canConnect);
            return canConnect;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Veritabanı bağlantı testi başarısız");
            return false;
        }
    }

    public async Task<bool> TestJobsTableAsync()
    {
        try
        {
            _logger.LogInformation("Jobs tablosu test ediliyor...");
            var jobCount = await _context.Jobs.CountAsync();
            _logger.LogInformation("Jobs tablosunda {JobCount} kayıt bulundu", jobCount);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Jobs tablosu testi başarısız - Tablo mevcut değil olabilir");
            return false;
        }
    }

    public async Task<JobEntity> CreateTestJobAsync()
    {
        try
        {
            var testJob = new JobEntity
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Test Job",
                Type = "TestJobType",
                Parameters = "{}",
                CreatedAt = DateTime.UtcNow,
                Status = JobStatus.Pending
            };

            _context.Jobs.Add(testJob);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("Test job oluşturuldu: {JobId}", testJob.Id);
            return testJob;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Test job oluşturulamadı");
            throw;
        }
    }
}
