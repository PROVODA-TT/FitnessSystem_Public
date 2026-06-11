namespace FitnessSystem.Application.Services;

/// <summary>
/// Интерфейс сервиса для экспорта отчетов
/// </summary>
public interface IReportService
{
    Task<byte[]> ExportClientsToCsvAsync();
    Task<byte[]> ExportEnrollmentsToCsvAsync(DateTime? start, DateTime? end);
    Task<byte[]> ExportRevenueToCsvAsync(DateTime start, DateTime end);
    Task<byte[]> ExportTrainingSessionsToCsvAsync(DateTime? start, DateTime? end);
}
