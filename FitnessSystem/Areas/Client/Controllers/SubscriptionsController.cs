using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Areas.Client.Controllers;

public class SubscriptionsController : ClientControllerBase
{
    private readonly ISubscriptionService _subscriptionService;
    private readonly IClientService _clientService;

    public SubscriptionsController(
        ISubscriptionService subscriptionService,
        IClientService clientService)
    {
        _subscriptionService = subscriptionService;
        _clientService = clientService;
    }

    public async Task<IActionResult> Index()
    {
        var userId = GetCurrentUserId();
        var client = await _clientService.GetClientByUserIdAsync(userId);
        
        if (client == null)
        {
            return NotFound("Клиент не найден");
        }

        var subscriptions = await _subscriptionService.GetClientSubscriptionsAsync(client.Id);
        
        return View(subscriptions);
    }

    public async Task<IActionResult> Buy()
    {
        var plans = await _subscriptionService.GetAllPlansAsync();
        
        // Разделяем на категории для красивого отображения
        var viewModel = new BuySubscriptionViewModel
        {
            GroupPlans = plans.Where(p => p.AllowGroupTrainings && !p.AllowIndividualTrainings).ToList(),
            IndividualPlans = plans.Where(p => p.AllowIndividualTrainings && !p.AllowGroupTrainings).ToList(),
            ComboPlans = plans.Where(p => p.AllowGroupTrainings && p.AllowIndividualTrainings).ToList()
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Buy(int planId)
    {
        var userId = GetCurrentUserId();
        var client = await _clientService.GetClientByUserIdAsync(userId);
        
        if (client == null)
        {
            TempData["Error"] = "Клиент не найден.";
            return RedirectToAction("Buy");
        }

        try
        {
            await _subscriptionService.PurchaseSubscriptionAsync(client.Id, planId);
            TempData["Success"] = "Абонемент успешно приобретён!";
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Ошибка при покупке: " + ex.Message;
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BuyAjax(int planId)
    {
        try
        {
            var userId = GetCurrentUserId();
            var client = await _clientService.GetClientByUserIdAsync(userId);

            if (client == null)
                return BadRequest(new { success = false, message = "Клиент не найден." });

            await _subscriptionService.PurchaseSubscriptionAsync(client.Id, planId);
            return Ok(new { success = true, message = "Абонемент успешно приобретён!" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = "Ошибка при покупке: " + ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetPlans()
    {
        var allPlans = await _subscriptionService.GetAllPlansAsync();
        var plans = allPlans.Select(p => new
        {
            p.Id,
            p.Name,
            p.Description,
            p.Price,
            p.IncludedVisits,
            p.DurationDays,
            p.AllowGroupTrainings,
            p.AllowIndividualTrainings,
            Category = p.AllowGroupTrainings && p.AllowIndividualTrainings ? "combo" :
                       p.AllowIndividualTrainings ? "individual" : "group"
        });
        return Ok(plans);
    }
}
    
public class BuySubscriptionViewModel
{
    public List<SubscriptionPlanDto> GroupPlans { get; set; } = new();
    public List<SubscriptionPlanDto> IndividualPlans { get; set; } = new();
    public List<SubscriptionPlanDto> ComboPlans { get; set; } = new();
}
