using FitnessSystem.Application.DTOs;
using FitnessSystem.Infrastructure.Repositories;
using FitnessSystem.Application.Services;
using Microsoft.EntityFrameworkCore;

namespace FitnessSystem.Application.Services;

public class AdminDashboardService : IAdminDashboardService
{
    private readonly IUnitOfWork _unitOfWork;

    public AdminDashboardService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<AdminDashboardDto> GetDashboardAsync()
    {
        var today = DateTime.Today;

        var totalClients = await _unitOfWork.Clients.Query().CountAsync();
        var totalTrainers = await _unitOfWork.Trainers.Query().CountAsync();
        var todaySessionsCount = await _unitOfWork.TrainingSessions.Query()
            .CountAsync(ts => ts.Date == today);

        var totalRevenue = await _unitOfWork.Subscriptions.Query()
            .Include(s => s.Plan)
            .SumAsync(s => s.Plan.Price);

        var popularTrainingTypes = await _unitOfWork.Enrollments.Query()
            .Include(e => e.TrainingSession)
            .ThenInclude(ts => ts.TrainingType)
            .GroupBy(e => new { e.TrainingSession.TrainingTypeId, e.TrainingSession.TrainingType.Name })
            .Select(g => new PopularTrainingTypeDto
            {
                TrainingTypeId = g.Key.TrainingTypeId,
                TrainingTypeName = g.Key.Name,
                EnrollmentsCount = g.Count()
            })
            .OrderByDescending(x => x.EnrollmentsCount)
            .Take(5)
            .ToListAsync();

        return new AdminDashboardDto
        {
            TotalClients = totalClients,
            TotalTrainers = totalTrainers,
            TodaySessionsCount = todaySessionsCount,
            TotalRevenue = totalRevenue,
            PopularTrainingTypes = popularTrainingTypes
        };
    }

    public async Task<List<ClientStatsDto>> GetClientStatsAsync()
    {
        var thirtyDaysAgo = DateTime.Today.AddDays(-30);

        var allClients = await _unitOfWork.Clients.Query()
            .Include(c => c.User)
            .Where(c => c.User.CreatedAt >= thirtyDaysAgo)
            .OrderBy(c => c.User.CreatedAt)
            .ToListAsync();

        var stats = new List<ClientStatsDto>();
        var clientCounts = allClients
            .GroupBy(c => c.User.CreatedAt.Date)
            .ToDictionary(g => g.Key, g => g.Count());

        for (var date = thirtyDaysAgo; date <= DateTime.Today; date = date.AddDays(1))
        {
            var newClients = clientCounts.GetValueOrDefault(date, 0);
            var activeClients = await _unitOfWork.Enrollments.Query()
                .Include(e => e.Client)
                .Where(e => e.TrainingSession.Date >= date && e.TrainingSession.Date < date.AddDays(1))
                .Select(e => e.ClientId)
                .Distinct()
                .CountAsync();

            stats.Add(new ClientStatsDto
            {
                Date = date,
                NewClientsCount = newClients,
                ActiveClientsCount = activeClients
            });
        }

        return stats;
    }

    public async Task<List<RevenueByPeriodDto>> GetRevenueByPeriodAsync(DateTime start, DateTime end)
    {
        var subscriptions = await _unitOfWork.Subscriptions.Query()
            .Include(s => s.Plan)
            .Where(s => s.StartDate >= start && s.StartDate <= end)
            .ToListAsync();

        var revenueByDate = subscriptions
            .GroupBy(s => s.StartDate.Date)
            .Select(g => new RevenueByPeriodDto
            {
                Date = g.Key,
                Revenue = g.Sum(s => s.Plan.Price)
            })
            .OrderBy(x => x.Date)
            .ToList();

        return revenueByDate;
    }
}
