using DynamicHangfire.Core.Entities;
using DynamicHangfire.Core.Interfaces;
using DynamicHangfire.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DynamicHangfire.Infrastructure.Repositories;

public class JobRepository : IJobRepository
{
    private readonly ApplicationDbContext _context;

    public JobRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<JobEntity>> GetAllAsync()
    {
        return await _context.Jobs
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync();
    }

    public async Task<JobEntity?> GetByIdAsync(string id)
    {
        return await _context.Jobs.FindAsync(id);
    }

    public async Task<JobEntity> CreateAsync(JobEntity job)
    {
        _context.Jobs.Add(job);
        await _context.SaveChangesAsync();
        return job;
    }

    public async Task<JobEntity> UpdateAsync(JobEntity job)
    {
        _context.Entry(job).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return job;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var job = await _context.Jobs.FindAsync(id);
        if (job == null)
            return false;

        _context.Jobs.Remove(job);
        await _context.SaveChangesAsync();
        return true;
    }
}
