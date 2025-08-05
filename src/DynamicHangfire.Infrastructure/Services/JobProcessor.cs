using DynamicHangfire.Core.Interfaces;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace DynamicHangfire.Infrastructure.Services;

public class JobProcessor : IJobProcessor
{
    private readonly ILogger<JobProcessor> _logger;

    public JobProcessor(ILogger<JobProcessor> logger)
    {
        _logger = logger;
    }

    public async Task<string> ProcessEmailJobAsync(Dictionary<string, object> parameters)
    {
        _logger.LogInformation("E-posta işi başlatılıyor. Parametreler: {Parameters}", JsonSerializer.Serialize(parameters));

        var to = parameters.GetValueOrDefault("to")?.ToString() ?? "";
        var subject = parameters.GetValueOrDefault("subject")?.ToString() ?? "";
        var body = parameters.GetValueOrDefault("body")?.ToString() ?? "";

        // E-posta gönderme simülasyonu
        await Task.Delay(2000);

        _logger.LogInformation("E-posta gönderildi: To={To}, Subject={Subject}", to, subject);
        return $"E-posta başarıyla gönderildi: {to}";
    }

    public async Task<string> ProcessDataExportJobAsync(Dictionary<string, object> parameters)
    {
        try
        {

        _logger.LogInformation("Veri dışa aktarma işi başlatılıyor. Parametreler: {Parameters}", JsonSerializer.Serialize(parameters));
        } catch (Exception e)
        {
            var ex = e;
        }

        var format = parameters.GetValueOrDefault("format")?.ToString() ?? "csv";
        var tableName = parameters.GetValueOrDefault("tableName")?.ToString() ?? "";

        // Veri dışa aktarma simülasyonu
        await Task.Delay(5000);

        var fileName = $"export_{tableName}_{DateTime.Now:yyyyMMdd_HHmmss}.{format}";
        _logger.LogInformation("Veri dışa aktarması tamamlandı: {FileName}", fileName);
        return $"Veri başarıyla dışa aktarıldı: {fileName}";
    }

    public async Task<string> ProcessReportGenerationJobAsync(Dictionary<string, object> parameters)
    {
        _logger.LogInformation("Rapor oluşturma işi başlatılıyor. Parametreler: {Parameters}", JsonSerializer.Serialize(parameters));

        var reportType = parameters.GetValueOrDefault("reportType")?.ToString() ?? "";
        var startDate = parameters.GetValueOrDefault("startDate")?.ToString() ?? "";
        var endDate = parameters.GetValueOrDefault("endDate")?.ToString() ?? "";

        // Rapor oluşturma simülasyonu
        await Task.Delay(3000);

        var reportFileName = $"report_{reportType}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
        _logger.LogInformation("Rapor oluşturuldu: {ReportFileName}", reportFileName);
        return $"Rapor başarıyla oluşturuldu: {reportFileName}";
    }

    public async Task<string> ProcessSmsJobAsync(Dictionary<string, object> parameters)
    {
        try
        {
            _logger.LogInformation("SMS işi başlatılıyor...");

            var phoneNumber = parameters.GetValueOrDefault("phoneNumber")?.ToString();
            var message = parameters.GetValueOrDefault("message")?.ToString();

            if (string.IsNullOrEmpty(phoneNumber) || string.IsNullOrEmpty(message))
            {
                throw new ArgumentException("Telefon numarası ve mesaj parametreleri zorunludur.");
            }

            _logger.LogInformation("SMS gönderiliyor: {PhoneNumber}", phoneNumber);

            // SMS gönderme simülasyonu
            await Task.Delay(1500);

            _logger.LogInformation("SMS başarıyla gönderildi: {PhoneNumber}", phoneNumber);
            return $"SMS başarıyla gönderildi: {phoneNumber}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SMS gönderilirken hata oluştu");
            throw;
        }
    }

    public async Task<string> ProcessCustomJobAsync(string jobType, Dictionary<string, object> parameters)
    {
        _logger.LogInformation("Özel iş işleniyor. Tip: {JobType}, Parametreler: {Parameters}",
            jobType, JsonSerializer.Serialize(parameters));

        // Özel iş işleme simülasyonu
        await Task.Delay(1000);

        _logger.LogInformation("Özel iş tamamlandı: {JobType}", jobType);
        return $"Özel iş başarıyla tamamlandı: {jobType}";
    }
}
