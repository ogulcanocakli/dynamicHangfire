namespace DynamicHangfire.Core.Entities;

public class JobEntity
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string? Parameters { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ScheduledAt { get; set; }
    public string? CronExpression { get; set; }
    public JobStatus Status { get; set; }
    public string? Result { get; set; }
    public string? ErrorMessage { get; set; }
}

public enum JobStatus
{
    Pending,
    Processing,
    Completed,
    Failed,
    Scheduled,
    Recurring
}
