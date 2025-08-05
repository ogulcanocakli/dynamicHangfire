namespace DynamicHangfire.Core.DTOs;

public record CreateBackgroundJobRequest(
    string JobName,
    string JobType,
    Dictionary<string, object>? Parameters = null
);

public record CreateScheduledJobRequest(
    string JobName,
    string JobType,
    DateTime ScheduledTime,
    Dictionary<string, object>? Parameters = null
);

public record CreateRecurringJobRequest(
    string JobName,
    string JobType,
    string CronExpression,
    Dictionary<string, object>? Parameters = null
);

public record JobResponse(
    string Id,
    string Name,
    string Type,
    string Status,
    DateTime CreatedAt,
    DateTime? ScheduledAt = null,
    string? CronExpression = null,
    string? Result = null,
    string? ErrorMessage = null
);
