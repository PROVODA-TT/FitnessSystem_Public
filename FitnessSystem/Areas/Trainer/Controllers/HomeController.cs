using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Areas.Trainer.Controllers;

public class HomeController : TrainerControllerBase
{
    private readonly ITrainingSessionService _trainingSessionService;
    private readonly IEnrollmentService _enrollmentService;
    private readonly ITrainerService _trainerService;

    public HomeController(
        ITrainingSessionService trainingSessionService,
        IEnrollmentService enrollmentService,
        ITrainerService trainerService)
    {
        _trainingSessionService = trainingSessionService;
        _enrollmentService = enrollmentService;
        _trainerService = trainerService;
    }

    public async Task<IActionResult> Index()
    {
        var userId = GetCurrentUserId();
        var trainer = await _trainerService.GetTrainerByUserIdAsync(userId);

        if (trainer == null)
            return RedirectToAction("Login", "Account", new { area = "" });

        var todaySessions = await _trainingSessionService.GetTodaySessionsForTrainerAsync(trainer.Id);
        var totalUpcomingClients = await _enrollmentService.GetTotalUpcomingEnrollmentsForTrainerAsync(trainer.Id);

        var dashboard = new TrainerDashboardDto
        {
            TodaySessions = todaySessions,
            TotalUpcomingClients = totalUpcomingClients
        };

        return View(dashboard);
    }
}

