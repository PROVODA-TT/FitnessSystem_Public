using FitnessSystem.Application.DTOs;
using FitnessSystem.Infrastructure.Repositories;
using FitnessSystem.Application.Services;
using Microsoft.EntityFrameworkCore;

namespace FitnessSystem.Application.Services;

public class TrainingSessionService : ITrainingSessionService
{
    private readonly IUnitOfWork _unitOfWork;

    public TrainingSessionService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<TrainingSessionDto>> GetAllTrainingSessionsAsync()
    {
        return await _unitOfWork.TrainingSessions.Query()
            .Include(ts => ts.TrainingType)
            .Include(ts => ts.Trainer)
            .ThenInclude(t => t.User)
            .Include(ts => ts.Enrollments)
            .Select(ts => new TrainingSessionDto
            {
                Id = ts.Id,
                TrainingTypeId = ts.TrainingTypeId,
                TrainingTypeName = ts.TrainingType.Name,
                TrainerId = ts.TrainerId,
                TrainerName = ts.Trainer.User.FullName,
                Date = ts.Date,
                Time = ts.Time,
                Duration = ts.Duration,
                IsGroup = ts.IsGroup,
                MaxParticipants = ts.MaxParticipants,
                CurrentParticipants = ts.Enrollments.Count
            })
            .OrderBy(ts => ts.Date)
            .ThenBy(ts => ts.Time)
            .ToListAsync();
    }

    public async Task<IEnumerable<TrainingSessionDto>> GetTrainingSessionsByDateAsync(DateTime date)
    {
        return await _unitOfWork.TrainingSessions.Query()
            .Include(ts => ts.TrainingType)
            .Include(ts => ts.Trainer)
            .ThenInclude(t => t.User)
            .Include(ts => ts.Enrollments)
            .Where(ts => ts.Date.Date == date.Date)
            .Select(ts => new TrainingSessionDto
            {
                Id = ts.Id,
                TrainingTypeId = ts.TrainingTypeId,
                TrainingTypeName = ts.TrainingType.Name,
                TrainerId = ts.TrainerId,
                TrainerName = ts.Trainer.User.FullName,
                Date = ts.Date,
                Time = ts.Time,
                Duration = ts.Duration,
                IsGroup = ts.IsGroup,
                MaxParticipants = ts.MaxParticipants,
                CurrentParticipants = ts.Enrollments.Count
            })
            .OrderBy(ts => ts.Time)
            .ToListAsync();
    }

    public async Task<TrainingSessionDto?> GetTrainingSessionByIdAsync(int id)
    {
        var trainingSession = await _unitOfWork.TrainingSessions.Query()
            .Include(ts => ts.TrainingType)
            .Include(ts => ts.Trainer)
            .ThenInclude(t => t.User)
            .Include(ts => ts.Enrollments)
            .FirstOrDefaultAsync(ts => ts.Id == id);

        if (trainingSession == null)
            return null;

        return new TrainingSessionDto
        {
            Id = trainingSession.Id,
            TrainingTypeId = trainingSession.TrainingTypeId,
            TrainingTypeName = trainingSession.TrainingType.Name,
            TrainerId = trainingSession.TrainerId,
            TrainerName = trainingSession.Trainer.User.FullName,
            Date = trainingSession.Date,
            Time = trainingSession.Time,
            Duration = trainingSession.Duration,
            IsGroup = trainingSession.IsGroup,
            MaxParticipants = trainingSession.MaxParticipants,
            CurrentParticipants = trainingSession.Enrollments.Count
        };
    }

    public async Task<TrainingSessionDto> CreateTrainingSessionAsync(CreateTrainingSessionDto dto)
    {
        if (dto.Date.Date < DateTime.Today)
            throw new InvalidOperationException("Нельзя создать занятие на прошедшую дату.");

        var trainingSession = new Infrastructure.Entities.TrainingSession
        {
            TrainingTypeId = dto.TrainingTypeId,
            TrainerId = dto.TrainerId,
            Date = dto.Date,
            Time = dto.Time,
            Duration = dto.Duration,
            IsGroup = dto.IsGroup,
            MaxParticipants = dto.MaxParticipants
        };

        await _unitOfWork.TrainingSessions.AddAsync(trainingSession);
        await _unitOfWork.SaveChangesAsync();

        return await GetTrainingSessionByIdAsync(trainingSession.Id)
            ?? throw new Exception("Failed to create training session");
    }

    public async Task<bool> UpdateTrainingSessionAsync(int id, CreateTrainingSessionDto dto)
    {
        if (dto.Date.Date < DateTime.Today)
            throw new InvalidOperationException("Нельзя изменить занятие на прошедшую дату.");

        var trainingSession = await _unitOfWork.TrainingSessions.GetByIdAsync(id);

        if (trainingSession == null)
            return false;

        trainingSession.TrainingTypeId = dto.TrainingTypeId;
        trainingSession.TrainerId = dto.TrainerId;
        trainingSession.Date = dto.Date;
        trainingSession.Time = dto.Time;
        trainingSession.Duration = dto.Duration;
        trainingSession.IsGroup = dto.IsGroup;
        trainingSession.MaxParticipants = dto.MaxParticipants;

        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteTrainingSessionAsync(int id)
    {
        var trainingSession = await _unitOfWork.TrainingSessions.GetByIdAsync(id);

        if (trainingSession == null)
            return false;

        _unitOfWork.TrainingSessions.Remove(trainingSession);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<CalendarEventDto>> GetCalendarEventsAsync(DateTime? start, DateTime? end, int? trainerId = null)
    {
        var query = _unitOfWork.TrainingSessions.Query()
            .Include(ts => ts.TrainingType)
            .Include(ts => ts.Trainer)
            .ThenInclude(t => t.User)
            .Include(ts => ts.Enrollments)
            .AsQueryable();

        if (start.HasValue)
            query = query.Where(ts => ts.Date >= start.Value);
        if (end.HasValue)
            query = query.Where(ts => ts.Date <= end.Value);
        if (trainerId.HasValue)
            query = query.Where(ts => ts.TrainerId == trainerId.Value);

        var sessions = await query
            .OrderBy(ts => ts.Date)
            .ThenBy(ts => ts.Time)
            .ToListAsync();

        var now = DateTime.Now;
        var upcomingSessions = sessions.Where(ts =>
        {
            var sessionEndDateTime = ts.Date.Add(ts.Time).AddMinutes(ts.Duration);
            return sessionEndDateTime > now;
        });

        return upcomingSessions.Select(ts =>
        {
            var startDateTime = ts.Date.Add(ts.Time);
            var endDateTime = startDateTime.AddMinutes(ts.Duration);
            var currentParticipants = ts.Enrollments?.Count ?? 0;

            var color = GetEventColor(ts, currentParticipants);

            return new CalendarEventDto
            {
                Id = ts.Id,
                Title = $"{ts.TrainingType.Name} — {ts.Trainer.User.FullName}",
                Start = startDateTime,
                End = endDateTime,
                Color = color,
                AllDay = false,
                ExtendedProps = new CalendarEventExtendedProps
                {
                    TrainingSessionId = ts.Id,
                    TrainingTypeName = ts.TrainingType.Name,
                    TrainerName = ts.Trainer.User.FullName,
                    Duration = ts.Duration,
                    IsGroup = ts.IsGroup,
                    MaxParticipants = ts.MaxParticipants,
                    CurrentParticipants = currentParticipants,
                    AvailableSlots = ts.MaxParticipants - currentParticipants
                }
            };
        });
    }

    public async Task<int> GetTodaySessionsCountAsync()
    {
        var today = DateTime.Today;
        return await _unitOfWork.TrainingSessions.Query()
            .CountAsync(ts => ts.Date == today);
    }

    public async Task<List<TodaySessionDto>> GetTodaySessionsForTrainerAsync(int trainerId)
    {
        var today = DateTime.Today;
        return await _unitOfWork.TrainingSessions.Query()
            .Include(ts => ts.TrainingType)
            .Include(ts => ts.Enrollments)
            .Where(ts => ts.TrainerId == trainerId && ts.Date == today)
            .OrderBy(ts => ts.Time)
            .Select(ts => new TodaySessionDto
            {
                TrainingSessionId = ts.Id,
                TrainingTypeName = ts.TrainingType.Name,
                Time = ts.Time,
                Duration = ts.Duration,
                IsGroup = ts.IsGroup,
                EnrolledClients = ts.Enrollments.Count,
                MaxParticipants = ts.MaxParticipants
            })
            .ToListAsync();
    }

    public async Task<int> GetUpcomingSessionsCountForTrainerAsync(int trainerId)
    {
        var today = DateTime.Today;
        return await _unitOfWork.TrainingSessions.Query()
            .CountAsync(ts => ts.TrainerId == trainerId && ts.Date >= today);
    }

    public async Task<IEnumerable<EnrollmentDto>> GetEnrollmentsBySessionIdAsync(int sessionId)
    {
        return await _unitOfWork.Enrollments.Query()
            .Include(e => e.Client)
            .ThenInclude(c => c.User)
            .Where(e => e.TrainingSessionId == sessionId)
            .OrderBy(e => e.EnrollmentDate)
            .Select(e => new EnrollmentDto
            {
                Id = e.Id,
                ClientId = e.ClientId,
                ClientName = e.Client.User.FullName,
                ClientPhone = e.Client.Phone,
                TrainingSessionId = e.TrainingSessionId,
                EnrollmentDate = e.EnrollmentDate
            })
            .ToListAsync();
    }

    private static string GetEventColor(Infrastructure.Entities.TrainingSession ts, int currentParticipants)
    {
        var availableSlots = ts.MaxParticipants - currentParticipants;
        var freePercent = (double)availableSlots / ts.MaxParticipants;

        if (availableSlots <= 0)
            return "#dc3545";
        if (availableSlots <= 3 || freePercent <= 0.30)
            return "#ffc107";
        if (freePercent > 0.50)
            return "#198754";
        return "#0d6efd";
    }
}
