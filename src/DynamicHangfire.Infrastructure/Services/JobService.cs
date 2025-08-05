using DynamicHangfire.Core.DTOs;
using DynamicHangfire.Core.Entities;
using DynamicHangfire.Core.Interfaces;
using Hangfire;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace DynamicHangfire.Infrastructure.Services;

public class JobService : IJobService
{
    private readonly IJobRepository _jobRepository;
    private readonly IJobProcessor _jobProcessor;
    private readonly IBackgroundJobClient _backgroundJobClient;
    private readonly IRecurringJobManager _recurringJobManager;
    private readonly ILogger<JobService> _logger;

    public JobService(
        IJobRepository jobRepository,
        IJobProcessor jobProcessor,
        IBackgroundJobClient backgroundJobClient,
        IRecurringJobManager recurringJobManager,
        ILogger<JobService> logger)
    {
        _jobRepository = jobRepository;
        _jobProcessor = jobProcessor;
        _backgroundJobClient = backgroundJobClient;
        _recurringJobManager = recurringJobManager;
        _logger = logger;
    }

    public async Task<string> CreateBackgroundJobAsync(CreateBackgroundJobRequest request)
    {
        var jobId = Guid.NewGuid().ToString();

        var jobEntity = new JobEntity
        {
            Id = jobId,
            Name = request.JobName,
            Type = request.JobType,
            Parameters = request.Parameters != null ? JsonSerializer.Serialize(request.Parameters) : null,
            CreatedAt = DateTime.UtcNow,
            Status = JobStatus.Pending
        };

        await _jobRepository.CreateAsync(jobEntity);

        var hangfireJobId = _backgroundJobClient.Enqueue(() => ProcessJobAsync(jobId, request.JobType, request.Parameters));
        
        _logger.LogInformation("Arka plan işi oluşturuldu: {JobId}, Hangfire ID: {HangfireJobId}", jobId, hangfireJobId);
        
        return jobId;
    }

    public async Task<string> CreateScheduledJobAsync(CreateScheduledJobRequest request)
    {
        var jobId = Guid.NewGuid().ToString();

        var jobEntity = new JobEntity
        {
            Id = jobId,
            Name = request.JobName,
            Type = request.JobType,
            Parameters = request.Parameters != null ? JsonSerializer.Serialize(request.Parameters) : null,
            CreatedAt = DateTime.UtcNow,
            ScheduledAt = request.ScheduledTime,
            Status = JobStatus.Scheduled
        };

        await _jobRepository.CreateAsync(jobEntity);

        var hangfireJobId = _backgroundJobClient.Schedule(() => ProcessJobAsync(jobId, request.JobType, request.Parameters), request.ScheduledTime);
        
        _logger.LogInformation("Zamanlanmış iş oluşturuldu: {JobId}, Hangfire ID: {HangfireJobId}", jobId, hangfireJobId);
        
        return jobId;
    }

    public async Task<string> CreateRecurringJobAsync(CreateRecurringJobRequest request)
    {
        var jobId = Guid.NewGuid().ToString();

        var jobEntity = new JobEntity
        {
            Id = jobId,
            Name = request.JobName,
            Type = request.JobType,
            Parameters = request.Parameters != null ? JsonSerializer.Serialize(request.Parameters) : null,
            CreatedAt = DateTime.UtcNow,
            CronExpression = request.CronExpression,
            Status = JobStatus.Recurring
        };

        await _jobRepository.CreateAsync(jobEntity);

        _recurringJobManager.AddOrUpdate(jobId, () => ProcessJobAsync(jobId, request.JobType, request.Parameters), request.CronExpression);
        
        _logger.LogInformation("Yinelenen iş oluşturuldu: {JobId}, Cron: {CronExpression}", jobId, request.CronExpression);
        
        return jobId;
    }

    public async Task<IEnumerable<JobResponse>> GetAllJobsAsync()
    {
        var jobs = await _jobRepository.GetAllAsync();
        return jobs.Select(MapToJobResponse);
    }

    public async Task<JobResponse?> GetJobByIdAsync(string jobId)
    {
        var job = await _jobRepository.GetByIdAsync(jobId);
        return job != null ? MapToJobResponse(job) : null;
    }

    public async Task<bool> DeleteJobAsync(string jobId)
    {
        var job = await _jobRepository.GetByIdAsync(jobId);
        if (job == null)
            return false;

        if (job.Status == JobStatus.Recurring)
        {
            _recurringJobManager.RemoveIfExists(jobId);
        }

        return await _jobRepository.DeleteAsync(jobId);
    }

    [Queue("default")]
    public async Task ProcessJobAsync(string jobId, string jobType, Dictionary<string, object>? parameters)
    {
        var job = await _jobRepository.GetByIdAsync(jobId);
        if (job == null)
        {
            _logger.LogWarning("İş bulunamadı: {JobId}", jobId);
            return;
        }

        job.Status = JobStatus.Processing;
        await _jobRepository.UpdateAsync(job);

        try
        {
            string result = jobType.ToLower() switch
            {
                "email" => await _jobProcessor.ProcessEmailJobAsync(parameters ?? new Dictionary<string, object>()),
                "dataexport" => await _jobProcessor.ProcessDataExportJobAsync(parameters ?? new Dictionary<string, object>()),
                "reportgeneration" => await _jobProcessor.ProcessReportGenerationJobAsync(parameters ?? new Dictionary<string, object>()),
                "sms" => await _jobProcessor.ProcessSmsJobAsync(parameters ?? new Dictionary<string, object>()),
                _ => await _jobProcessor.ProcessCustomJobAsync(jobType, parameters ?? new Dictionary<string, object>())
            };

            job.Status = JobStatus.Completed;
            job.Result = result;
            
            _logger.LogInformation("İş başarıyla tamamlandı: {JobId}", jobId);
        }
        catch (Exception ex)
        {
            job.Status = JobStatus.Failed;
            job.ErrorMessage = ex.Message;
            
            _logger.LogError(ex, "İş başarısız oldu: {JobId}", jobId);
        }

        await _jobRepository.UpdateAsync(job);
    }

    private static JobResponse MapToJobResponse(JobEntity job)
    {
        return new JobResponse(
            job.Id,
            job.Name,
            job.Type,
            job.Status.ToString(),
            job.CreatedAt,
            job.ScheduledAt,
            job.CronExpression,
            job.Result,
            job.ErrorMessage
        );
    }
}
