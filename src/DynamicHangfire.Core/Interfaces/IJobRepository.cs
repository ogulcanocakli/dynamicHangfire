using DynamicHangfire.Core.Entities;

namespace DynamicHangfire.Core.Interfaces;

public interface IJobRepository
{
    Task<IEnumerable<JobEntity>> GetAllAsync();
    Task<JobEntity?> GetByIdAsync(string id);
    Task<JobEntity> CreateAsync(JobEntity job);
    Task<JobEntity> UpdateAsync(JobEntity job);
    Task<bool> DeleteAsync(string id);
}
