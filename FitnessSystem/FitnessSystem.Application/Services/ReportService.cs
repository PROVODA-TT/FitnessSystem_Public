using System.Text;
using FitnessSystem.Infrastructure.Repositories;
using FitnessSystem.Application.Services;
using Microsoft.EntityFrameworkCore;

namespace FitnessSystem.Application.Services;

public class ReportService : IReportService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReportService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<byte[]> ExportClientsToCsvAsync()
    {
        var clients = await _unitOfWork.Clients.Query()
            .AsNoTracking()
            .Include(c => c.User)
            .Include(c => c.Subscriptions)
            .OrderBy(c => c.User.FullName)
            .ToListAsync();

        var csv = new StringBuilder();
        csv.AppendLine("ID;ФИО;Email;Телефон;Дата регистрации;Количество абонементов");

        foreach (var c in clients)
        {
            csv.AppendLine($"{c.Id};{EscapeCsv(c.User?.FullName ?? "")};{EscapeCsv(c.User?.Email ?? "")};{EscapeCsv(c.Phone ?? "")};{c.User?.CreatedAt:dd.MM.yyyy HH:mm};{c.Subscriptions?.Count ?? 0}");
        }

        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
    }

    public async Task<byte[]> ExportEnrollmentsToCsvAsync(DateTime? start, DateTime? end)
    {
        var query = _unitOfWork.Enrollments.Query()
            .AsNoTracking()
            .Include(e => e.Client).ThenInclude(c => c.User)
            .Include(e => e.TrainingSession).ThenInclude(ts => ts.TrainingType)
            .Include(e => e.TrainingSession).ThenInclude(ts => ts.Trainer).ThenInclude(t => t.User)
            .AsQueryable();

        if (start.HasValue)
            query = query.Where(e => e.TrainingSession.Date >= start.Value);
        if (end.HasValue)
            query = query.Where(e => e.TrainingSession.Date <= end.Value);

        var enrollments = await query
            .OrderByDescending(e => e.EnrollmentDate)
            .ToListAsync();

        var csv = new StringBuilder();
        csv.AppendLine("ID;Клиент;Email клиента;Телефон;Тип тренировки;Тренер;Дата тренировки;Время;Дата записи");

        foreach (var e in enrollments)
        {
            var clientName = e.Client?.User?.FullName ?? "";
            var clientEmail = e.Client?.User?.Email ?? "";
            var clientPhone = e.Client?.Phone ?? "";
            var trainingType = e.TrainingSession?.TrainingType?.Name ?? "";
            var trainerName = e.TrainingSession?.Trainer?.User?.FullName ?? "";
            csv.AppendLine($"{e.Id};{EscapeCsv(clientName)};{EscapeCsv(clientEmail)};{EscapeCsv(clientPhone)};{EscapeCsv(trainingType)};{EscapeCsv(trainerName)};{e.TrainingSession?.Date:dd.MM.yyyy};{e.TrainingSession?.Time:hh\\:mm};{e.EnrollmentDate:dd.MM.yyyy HH:mm}");
        }

        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
    }

    public async Task<byte[]> ExportRevenueToCsvAsync(DateTime start, DateTime end)
    {
        var subscriptions = await _unitOfWork.Subscriptions.Query()
            .AsNoTracking()
            .Include(s => s.Plan)
            .Include(s => s.Client).ThenInclude(c => c.User)
            .Where(s => s.StartDate >= start && s.StartDate <= end)
            .OrderBy(s => s.StartDate)
            .ToListAsync();

        var csv = new StringBuilder();
        csv.AppendLine("ID;Клиент;Email;План абонемента;Цена;Дата начала;Дата окончания");

        foreach (var s in subscriptions)
        {
            var clientName = s.Client?.User?.FullName ?? "";
            var clientEmail = s.Client?.User?.Email ?? "";
            var planName = s.Plan?.Name ?? "";
            csv.AppendLine($"{s.Id};{EscapeCsv(clientName)};{EscapeCsv(clientEmail)};{EscapeCsv(planName)};{s.Plan?.Price:F2};{s.StartDate:dd.MM.yyyy};{s.EndDate:dd.MM.yyyy}");
        }

        var totalRevenue = subscriptions.Sum(s => s.Plan?.Price ?? 0);
        csv.AppendLine($";;;;;Итого:{totalRevenue:F2};");

        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
    }

    public async Task<byte[]> ExportTrainingSessionsToCsvAsync(DateTime? start, DateTime? end)
    {
        var query = _unitOfWork.TrainingSessions.Query()
            .AsNoTracking()
            .Include(ts => ts.TrainingType)
            .Include(ts => ts.Trainer).ThenInclude(t => t.User)
            .Include(ts => ts.Enrollments)
            .AsQueryable();

        if (start.HasValue)
            query = query.Where(ts => ts.Date >= start.Value);
        if (end.HasValue)
            query = query.Where(ts => ts.Date <= end.Value);

        var sessions = await query
            .OrderBy(ts => ts.Date)
            .ThenBy(ts => ts.Time)
            .ToListAsync();

        var csv = new StringBuilder();
        csv.AppendLine("ID;Тип тренировки;Тренер;Дата;Время;Длительность (мин);Групповая;Макс. участников;Записано");

        foreach (var s in sessions)
        {
            var trainingType = s.TrainingType?.Name ?? "";
            var trainerName = s.Trainer?.User?.FullName ?? "";
            csv.AppendLine($"{s.Id};{EscapeCsv(trainingType)};{EscapeCsv(trainerName)};{s.Date:dd.MM.yyyy};{s.Time:hh\\:mm};{s.Duration};{(s.IsGroup ? "Да" : "Нет")};{s.MaxParticipants};{s.Enrollments?.Count ?? 0}");
        }

        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
    }

    private static string EscapeCsv(string value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        if (value.Contains(';') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        return value;
    }
}
