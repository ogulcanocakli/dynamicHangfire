namespace DynamicHangfire.Core.Interfaces;

public interface IJobProcessor
{
    Task<string> ProcessEmailJobAsync(Dictionary<string, object> parameters);
    Task<string> ProcessDataExportJobAsync(Dictionary<string, object> parameters);
    Task<string> ProcessReportGenerationJobAsync(Dictionary<string, object> parameters);
    Task<string> ProcessSmsJobAsync(Dictionary<string, object> parameters);
    Task<string> ProcessCustomJobAsync(string jobType, Dictionary<string, object> parameters);
}
