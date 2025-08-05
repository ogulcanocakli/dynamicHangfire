using DynamicHangfire.Core.DTOs;
using DynamicHangfire.Core.Entities;

namespace DynamicHangfire.Core.Interfaces;

public interface IJobService
{
    Task<string> CreateBackgroundJobAsync(CreateBackgroundJobRequest request);
    Task<string> CreateScheduledJobAsync(CreateScheduledJobRequest request);
    Task<string> CreateRecurringJobAsync(CreateRecurringJobRequest request);
    Task<IEnumerable<JobResponse>> GetAllJobsAsync();
    Task<JobResponse?> GetJobByIdAsync(string jobId);
    Task<bool> DeleteJobAsync(string jobId);
}
