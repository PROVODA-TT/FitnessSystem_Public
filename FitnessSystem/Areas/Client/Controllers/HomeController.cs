using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using FitnessSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitnessSystem.Areas.Client.Controllers;

public class HomeController : ClientControllerBase
{
    private readonly IClientService _clientService;
    private readonly ISubscriptionService _subscriptionService;
    private readonly IEnrollmentService _enrollmentService;

    public HomeController(
        IClientService clientService,
        ISubscriptionService subscriptionService,
        IEnrollmentService enrollmentService)
    {
        _clientService = clientService;
        _subscriptionService = subscriptionService;
        _enrollmentService = enrollmentService;
    }

    public async Task<IActionResult> Index()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var client = await _clientService.GetClientByUserIdAsync(userId);

        if (client == null)
            return RedirectToAction("Login", "Account", new { area = "" });

        var activeSubscription = await _subscriptionService.GetActiveSubscriptionInfoAsync(client.Id);
        var upcomingSessions = await _enrollmentService.GetUpcomingSessionsForClientAsync(client.Id, 3);

        var subscriptionExpiringSoon = false;
        var daysUntilExpiration = 0;

        if (activeSubscription != null)
        {
            daysUntilExpiration = (activeSubscription.EndDate - DateTime.Today).Days;
            subscriptionExpiringSoon = daysUntilExpiration < 3 && daysUntilExpiration >= 0;
        }

        var dashboard = new ClientDashboardDto
        {
            ActiveSubscription = activeSubscription,
            UpcomingSessions = upcomingSessions,
            SubscriptionExpiringSoon = subscriptionExpiringSoon,
            DaysUntilExpiration = daysUntilExpiration
        };

        return View(dashboard);
    }
}
