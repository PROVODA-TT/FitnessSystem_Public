using FitnessSystem.Application.DTOs;

namespace FitnessSystem.Application.Services;

/// <summary>
/// Интерфейс сервиса для работы с тренировочными занятиями
/// </summary>
public interface ITrainingSessionService
{
    Task<IEnumerable<TrainingSessionDto>> GetAllTrainingSessionsAsync();
    Task<IEnumerable<TrainingSessionDto>> GetTrainingSessionsByDateAsync(DateTime date);
    Task<TrainingSessionDto?> GetTrainingSessionByIdAsync(int id);
    Task<TrainingSessionDto> CreateTrainingSessionAsync(CreateTrainingSessionDto dto);
    Task<bool> UpdateTrainingSessionAsync(int id, CreateTrainingSessionDto dto);
    Task<bool> DeleteTrainingSessionAsync(int id);
    Task<IEnumerable<CalendarEventDto>> GetCalendarEventsAsync(DateTime? start, DateTime? end, int? trainerId = null);
    Task<int> GetTodaySessionsCountAsync();
    Task<List<TodaySessionDto>> GetTodaySessionsForTrainerAsync(int trainerId);
    Task<int> GetUpcomingSessionsCountForTrainerAsync(int trainerId);
    Task<IEnumerable<EnrollmentDto>> GetEnrollmentsBySessionIdAsync(int sessionId);
}








