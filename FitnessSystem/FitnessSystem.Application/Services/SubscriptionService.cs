using FitnessSystem.Application.DTOs;
using FitnessSystem.Infrastructure.Repositories;
using FitnessSystem.Application.Services;
using Microsoft.EntityFrameworkCore;

namespace FitnessSystem.Application.Services;

public class SubscriptionService : ISubscriptionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;

    public SubscriptionService(IUnitOfWork unitOfWork, IEmailService emailService)
    {
        _unitOfWork = unitOfWork;
        _emailService = emailService;
    }

    public async Task<IEnumerable<SubscriptionPlanDto>> GetAllPlansAsync()
    {
        return await _unitOfWork.SubscriptionPlans.Query()
            .AsNoTracking()
            .OrderBy(p => p.Price)
            .Select(p => new SubscriptionPlanDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                IncludedVisits = p.IncludedVisits,
                DurationDays = p.DurationDays,
                AllowGroupTrainings = p.AllowGroupTrainings,
                AllowIndividualTrainings = p.AllowIndividualTrainings,
                Price = p.Price
            })
            .ToListAsync();
    }

    public async Task<SubscriptionPlanDto?> GetPlanByIdAsync(int id)
    {
        return await _unitOfWork.SubscriptionPlans.Query()
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new SubscriptionPlanDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                IncludedVisits = p.IncludedVisits,
                DurationDays = p.DurationDays,
                AllowGroupTrainings = p.AllowGroupTrainings,
                AllowIndividualTrainings = p.AllowIndividualTrainings,
                Price = p.Price
            })
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<SubscriptionDto>> GetClientSubscriptionsAsync(int clientId)
    {
        return await _unitOfWork.Subscriptions.Query()
            .Include(s => s.Plan)
            .Include(s => s.Client)
            .ThenInclude(c => c.User)
            .Where(s => s.ClientId == clientId)
            .OrderByDescending(s => s.StartDate)
            .Select(s => new SubscriptionDto
            {
                Id = s.Id,
                ClientId = s.ClientId,
                ClientName = s.Client.User.FullName,
                SubscriptionPlanId = s.SubscriptionPlanId,
                PlanName = s.Plan.Name,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                RemainingVisits = s.RemainingVisits,
                IsActive = s.IsActive
            })
            .ToListAsync();
    }

    public async Task<SubscriptionDto> PurchaseSubscriptionAsync(int clientId, int planId)
    {
        var client = await _unitOfWork.Clients.Query()
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.Id == clientId);

        if (client == null)
            throw new ArgumentException("Клиент не найден");

        var plan = await _unitOfWork.SubscriptionPlans.GetByIdAsync(planId);
        if (plan == null)
            throw new ArgumentException("План абонемента не найден");

        var today = DateTime.Today;
        var subscription = new Infrastructure.Entities.Subscription
        {
            ClientId = clientId,
            SubscriptionPlanId = planId,
            StartDate = today,
            EndDate = today.AddDays(plan.DurationDays),
            RemainingVisits = plan.IncludedVisits,
            IsActive = true
        };

        await _unitOfWork.Subscriptions.AddAsync(subscription);
        await _unitOfWork.SaveChangesAsync();

        try
        {
            if (!string.IsNullOrEmpty(client.User.Email))
            {
                await _emailService.SendSubscriptionActivatedEmailAsync(
                    client.User.Email,
                    client.User.FullName,
                    plan.Name,
                    subscription.EndDate,
                    plan.IncludedVisits);
            }
        }
        catch { }

        return new SubscriptionDto
        {
            Id = subscription.Id,
            ClientId = subscription.ClientId,
            ClientName = client.User.FullName,
            SubscriptionPlanId = subscription.SubscriptionPlanId,
            PlanName = plan.Name,
            StartDate = subscription.StartDate,
            EndDate = subscription.EndDate,
            RemainingVisits = subscription.RemainingVisits,
            IsActive = subscription.IsActive
        };
    }

    public async Task<decimal> GetTotalRevenueAsync()
    {
        return await _unitOfWork.Subscriptions.Query()
            .Include(s => s.Plan)
            .SumAsync(s => s.Plan.Price);
    }

    public async Task<SubscriptionInfoDto?> GetActiveSubscriptionInfoAsync(int clientId)
    {
        var today = DateTime.Today;

        var subscription = await _unitOfWork.Subscriptions.Query()
            .Include(s => s.Plan)
            .Where(s => s.ClientId == clientId)
            .Where(s => s.IsActive && s.EndDate >= today)
            .Where(s => s.RemainingVisits > 0)
            .OrderByDescending(s => s.EndDate)
            .FirstOrDefaultAsync();

        if (subscription == null)
            return null;

        return new SubscriptionInfoDto
        {
            Id = subscription.Id,
            PlanName = subscription.Plan.Name,
            StartDate = subscription.StartDate,
            EndDate = subscription.EndDate,
            TotalVisits = subscription.Plan.IncludedVisits,
            RemainingVisits = subscription.RemainingVisits
        };
    }
}
