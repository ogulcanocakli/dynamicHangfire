using DynamicHangfire.Core.DTOs;
using DynamicHangfire.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DynamicHangfire.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobsController : ControllerBase
{
    private readonly IJobService _jobService;
    private readonly ILogger<JobsController> _logger;

    public JobsController(IJobService jobService, ILogger<JobsController> logger)
    {
        _jobService = jobService;
        _logger = logger;
    }

    /// <summary>
    /// Tüm işleri listeler
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<JobResponse>>> GetAllJobs()
    {
        var jobs = await _jobService.GetAllJobsAsync();
        return Ok(jobs);
    }

    /// <summary>
    /// Belirtilen ID'ye sahip işi getirir
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<JobResponse>> GetJob(string id)
    {
        var job = await _jobService.GetJobByIdAsync(id);
        if (job == null)
            return NotFound($"İş bulunamadı: {id}");

        return Ok(job);
    }

    /// <summary>
    /// Belirtilen işi siler
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteJob(string id)
    {
        try
        {
            var deleted = await _jobService.DeleteJobAsync(id);
            if (!deleted)
                return NotFound($"İş bulunamadı: {id}");

            _logger.LogInformation("İş silindi: {JobId}", id);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İş silinirken hata oluştu: {JobId}", id);
            return BadRequest($"İş silinemedi: {ex.Message}");
        }
    }

    /// <summary>
    /// Yeni bir arka plan işi oluşturur
    /// </summary>
    [HttpPost("background")]
    public async Task<ActionResult<string>> CreateBackgroundJob([FromBody] CreateBackgroundJobRequest request)
    {
        try
        {
            var jobId = await _jobService.CreateBackgroundJobAsync(request);
            _logger.LogInformation("Arka plan işi oluşturuldu: {JobId}", jobId);
            return CreatedAtAction(nameof(GetJob), new { id = jobId }, jobId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Arka plan işi oluşturulurken hata oluştu");
            return BadRequest($"İş oluşturulamadı: {ex.Message}");
        }
    }

    /// <summary>
    /// Zamanlanmış bir iş oluşturur
    /// </summary>
    [HttpPost("scheduled")]
    public async Task<ActionResult<string>> CreateScheduledJob([FromBody] CreateScheduledJobRequest request)
    {
        try
        {
            if (request.ScheduledTime <= DateTime.UtcNow)
                return BadRequest("Zamanlanan tarih gelecekte olmalıdır");

            var jobId = await _jobService.CreateScheduledJobAsync(request);
            _logger.LogInformation("Zamanlanmış iş oluşturuldu: {JobId}", jobId);
            return CreatedAtAction(nameof(GetJob), new { id = jobId }, jobId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Zamanlanmış iş oluşturulurken hata oluştu");
            return BadRequest($"İş oluşturulamadı: {ex.Message}");
        }
    }

    /// <summary>
    /// Yinelenen bir iş oluşturur
    /// </summary>
    [HttpPost("recurring")]
    public async Task<ActionResult<string>> CreateRecurringJob([FromBody] CreateRecurringJobRequest request)
    {
        try
        {
            var jobId = await _jobService.CreateRecurringJobAsync(request);
            _logger.LogInformation("Yinelenen iş oluşturuldu: {JobId}", jobId);
            return CreatedAtAction(nameof(GetJob), new { id = jobId }, jobId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Yinelenen iş oluşturulurken hata oluştu");
            return BadRequest($"İş oluşturulamadı: {ex.Message}");
        }
    }
}
