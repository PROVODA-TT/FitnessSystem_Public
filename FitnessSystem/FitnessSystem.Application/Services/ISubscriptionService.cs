using FitnessSystem.Application.DTOs;

namespace FitnessSystem.Application.Services;

public interface ISubscriptionService
{
    Task<IEnumerable<SubscriptionPlanDto>> GetAllPlansAsync();
    Task<SubscriptionPlanDto?> GetPlanByIdAsync(int id);
    Task<IEnumerable<SubscriptionDto>> GetClientSubscriptionsAsync(int clientId);
    Task<SubscriptionDto> PurchaseSubscriptionAsync(int clientId, int planId);
    Task<decimal> GetTotalRevenueAsync();
    Task<SubscriptionInfoDto?> GetActiveSubscriptionInfoAsync(int clientId);
}

