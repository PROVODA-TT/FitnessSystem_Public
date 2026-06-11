using FitnessSystem.Application.DTOs;
using FitnessSystem.Infrastructure.Repositories;
using FitnessSystem.Application.Services;
using Microsoft.EntityFrameworkCore;

namespace FitnessSystem.Application.Services;

public class EnrollmentService : IEnrollmentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;

    public EnrollmentService(IUnitOfWork unitOfWork, IEmailService emailService)
    {
        _unitOfWork = unitOfWork;
        _emailService = emailService;
    }

    public async Task<IEnumerable<EnrollmentDto>> GetAllEnrollmentsAsync()
    {
        return await _unitOfWork.Enrollments.Query()
            .Include(e => e.Client)
            .ThenInclude(c => c.User)
            .Include(e => e.TrainingSession)
            .ThenInclude(ts => ts.TrainingType)
            .Select(e => new EnrollmentDto
            {
                Id = e.Id,
                ClientId = e.ClientId,
                ClientName = e.Client.User.FullName,
                ClientPhone = e.Client.Phone,
                TrainingSessionId = e.TrainingSessionId,
                TrainingSessionInfo = $"{e.TrainingSession.TrainingType.Name} - {e.TrainingSession.Date:dd.MM.yyyy} {e.TrainingSession.Time:hh\\:mm}",
                TrainingSessionDate = e.TrainingSession.Date,
                EnrollmentDate = e.EnrollmentDate
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByClientIdAsync(int clientId)
    {
        return await _unitOfWork.Enrollments.Query()
            .Include(e => e.Client)
            .ThenInclude(c => c.User)
            .Include(e => e.TrainingSession)
            .ThenInclude(ts => ts.TrainingType)
            .Where(e => e.ClientId == clientId)
            .Select(e => new EnrollmentDto
            {
                Id = e.Id,
                ClientId = e.ClientId,
                ClientName = e.Client.User.FullName,
                ClientPhone = e.Client.Phone,
                TrainingSessionId = e.TrainingSessionId,
                TrainingSessionInfo = $"{e.TrainingSession.TrainingType.Name} - {e.TrainingSession.Date:dd.MM.yyyy} {e.TrainingSession.Time:hh\\:mm}",
                TrainingSessionDate = e.TrainingSession.Date,
                EnrollmentDate = e.EnrollmentDate
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByTrainingSessionIdAsync(int trainingSessionId)
    {
        return await _unitOfWork.Enrollments.Query()
            .Include(e => e.Client)
            .ThenInclude(c => c.User)
            .Include(e => e.TrainingSession)
            .ThenInclude(ts => ts.TrainingType)
            .Where(e => e.TrainingSessionId == trainingSessionId)
            .Select(e => new EnrollmentDto
            {
                Id = e.Id,
                ClientId = e.ClientId,
                ClientName = e.Client.User.FullName,
                ClientPhone = e.Client.Phone,
                TrainingSessionId = e.TrainingSessionId,
                TrainingSessionInfo = $"{e.TrainingSession.TrainingType.Name} - {e.TrainingSession.Date:dd.MM.yyyy} {e.TrainingSession.Time:hh\\:mm}",
                TrainingSessionDate = e.TrainingSession.Date,
                EnrollmentDate = e.EnrollmentDate
            })
            .ToListAsync();
    }

    public async Task<EnrollmentDto?> GetEnrollmentByIdAsync(int id)
    {
        var enrollment = await _unitOfWork.Enrollments.Query()
            .Include(e => e.Client)
            .ThenInclude(c => c.User)
            .Include(e => e.TrainingSession)
            .ThenInclude(ts => ts.TrainingType)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (enrollment == null)
            return null;

        return new EnrollmentDto
        {
            Id = enrollment.Id,
            ClientId = enrollment.ClientId,
            ClientName = enrollment.Client.User.FullName,
            ClientPhone = enrollment.Client.Phone,
            TrainingSessionId = enrollment.TrainingSessionId,
            TrainingSessionInfo = $"{enrollment.TrainingSession.TrainingType.Name} - {enrollment.TrainingSession.Date:dd.MM.yyyy} {enrollment.TrainingSession.Time:hh\\:mm}",
            TrainingSessionDate = enrollment.TrainingSession.Date,
            EnrollmentDate = enrollment.EnrollmentDate
        };
    }

    public async Task<EnrollmentDto> CreateEnrollmentAsync(CreateEnrollmentDto dto)
    {
        return await EnrollClientAsync(dto.ClientId, dto.TrainingSessionId);
    }

    public async Task<EnrollmentDto> EnrollClientAsync(int clientId, int trainingSessionId)
    {
        var client = await _unitOfWork.Clients.GetByIdAsync(clientId);
        if (client == null)
            throw new ArgumentException("Client not found", nameof(clientId));

        var trainingSession = await _unitOfWork.TrainingSessions.Query()
            .Include(ts => ts.Enrollments)
            .Include(ts => ts.TrainingType)
            .Include(ts => ts.Trainer)
            .ThenInclude(t => t.User)
            .FirstOrDefaultAsync(ts => ts.Id == trainingSessionId);

        if (trainingSession == null)
            throw new ArgumentException("Training session not found", nameof(trainingSessionId));

        var sessionEndDateTime = trainingSession.Date.Add(trainingSession.Time).AddMinutes(trainingSession.Duration);
        if (sessionEndDateTime < DateTime.Now)
            throw new InvalidOperationException("Нельзя записаться на завершённую тренировку.");

        var existingEnrollment = await _unitOfWork.Enrollments.Query()
            .FirstOrDefaultAsync(e => e.ClientId == clientId && e.TrainingSessionId == trainingSessionId);

        if (existingEnrollment != null)
            throw new InvalidOperationException("Вы уже записаны на эту тренировку.");

        var activeCount = trainingSession.Enrollments.Count;
        if (activeCount >= trainingSession.MaxParticipants)
            throw new InvalidOperationException("Нет свободных мест.");

        var subscription = await GetActiveSubscriptionForSessionAsync(clientId, trainingSession.IsGroup);
        if (subscription != null)
        {
            if (subscription.RemainingVisits <= 0)
                throw new InvalidOperationException("У вас недостаточно посещений на абонементе.");

            subscription.RemainingVisits--;
        }

        var enrollment = new Infrastructure.Entities.Enrollment
        {
            ClientId = clientId,
            TrainingSessionId = trainingSessionId,
            EnrollmentDate = DateTime.Now
        };

        await _unitOfWork.Enrollments.AddAsync(enrollment);
        await _unitOfWork.SaveChangesAsync();

        try
        {
            var userClient = await _unitOfWork.Clients.Query()
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == clientId);

            if (userClient?.User?.Email != null)
            {
                await _emailService.SendTrainingReminderEmailAsync(
                    userClient.User.Email,
                    userClient.User.FullName,
                    trainingSession.TrainingType.Name,
                    trainingSession.Date,
                    trainingSession.Time,
                    trainingSession.Trainer.User.FullName);
            }
        }
        catch { }

        return await GetEnrollmentByIdAsync(enrollment.Id)
            ?? throw new Exception("Failed to create enrollment");
    }

    public async Task<bool> DeleteEnrollmentAsync(int id)
    {
        var enrollment = await _unitOfWork.Enrollments.GetByIdAsync(id);

        if (enrollment == null)
            return false;

        _unitOfWork.Enrollments.Remove(enrollment);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> CancelEnrollmentAsync(int id, TimeSpan? minTimeBeforeStart = null)
    {
        var enrollment = await _unitOfWork.Enrollments.Query()
            .Include(e => e.TrainingSession)
            .Include(e => e.Client)
            .ThenInclude(c => c.Subscriptions)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (enrollment == null)
            return false;

        var subscription = await GetActiveSubscriptionForSessionAsync(
            enrollment.ClientId,
            enrollment.TrainingSession.IsGroup);

        if (subscription != null)
        {
            subscription.RemainingVisits++;
        }

        _unitOfWork.Enrollments.Remove(enrollment);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> CancelEnrollmentByClientAndSessionAsync(int clientId, int trainingSessionId, TimeSpan? minTimeBeforeStart = null)
    {
        var enrollment = await _unitOfWork.Enrollments.Query()
            .FirstOrDefaultAsync(e => e.ClientId == clientId && e.TrainingSessionId == trainingSessionId);

        if (enrollment == null)
            return false;

        return await CancelEnrollmentAsync(enrollment.Id, minTimeBeforeStart);
    }

    public async Task<List<PopularTrainingTypeDto>> GetPopularTrainingTypesAsync(int count = 3)
    {
        return await _unitOfWork.Enrollments.Query()
            .Include(e => e.TrainingSession)
            .ThenInclude(ts => ts.TrainingType)
            .AsNoTracking()
            .GroupBy(e => new { e.TrainingSession.TrainingTypeId, e.TrainingSession.TrainingType.Name })
            .Select(g => new PopularTrainingTypeDto
            {
                TrainingTypeId = g.Key.TrainingTypeId,
                TrainingTypeName = g.Key.Name,
                EnrollmentsCount = g.Count()
            })
            .OrderByDescending(x => x.EnrollmentsCount)
            .Take(count)
            .ToListAsync();
    }

    public async Task<int> GetTotalUpcomingEnrollmentsForTrainerAsync(int trainerId)
    {
        var today = DateTime.Today;
        return await _unitOfWork.Enrollments.Query()
            .Include(e => e.TrainingSession)
            .CountAsync(e => e.TrainingSession.TrainerId == trainerId && e.TrainingSession.Date >= today);
    }

    public async Task<List<UpcomingSessionDto>> GetUpcomingSessionsForClientAsync(int clientId, int count = 3)
    {
        var today = DateTime.Today;
        var now = DateTime.Now;

        var enrollments = await _unitOfWork.Enrollments.Query()
            .Include(e => e.TrainingSession)
            .ThenInclude(ts => ts.TrainingType)
            .Include(e => e.TrainingSession)
            .ThenInclude(ts => ts.Trainer)
            .ThenInclude(t => t.User)
            .Where(e => e.ClientId == clientId)
            .Where(e => e.TrainingSession.Date >= today)
            .OrderBy(e => e.TrainingSession.Date)
            .ThenBy(e => e.TrainingSession.Time)
            .ToListAsync();

        var upcomingEnrollments = enrollments
            .Where(e => e.TrainingSession.Date > today ||
                       (e.TrainingSession.Date == today && e.TrainingSession.Time >= now.TimeOfDay))
            .Take(count)
            .Select(e => new UpcomingSessionDto
            {
                TrainingSessionId = e.TrainingSessionId,
                TrainingTypeName = e.TrainingSession.TrainingType.Name,
                Date = e.TrainingSession.Date,
                Time = e.TrainingSession.Time,
                TrainerName = e.TrainingSession.Trainer.User.FullName
            })
            .ToList();

        return upcomingEnrollments;
    }

    private async Task<Infrastructure.Entities.Subscription?> GetActiveSubscriptionForSessionAsync(int clientId, bool isGroupSession)
    {
        var today = DateTime.Today;

        return await _unitOfWork.Subscriptions.Query()
            .Include(s => s.Plan)
            .Where(s => s.ClientId == clientId)
            .Where(s => s.IsActive)
            .Where(s => s.EndDate >= today)
            .Where(s => s.RemainingVisits > 0)
            .Where(s => isGroupSession ? s.Plan.AllowGroupTrainings : s.Plan.AllowIndividualTrainings)
            .OrderBy(s => s.EndDate)
            .FirstOrDefaultAsync();
    }
}
