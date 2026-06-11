using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Areas.Admin.Controllers;

public class HomeController : AdminControllerBase
{
    private readonly IAdminDashboardService _dashboardService;
    private readonly IReportService _reportService;

    public HomeController(IAdminDashboardService dashboardService, IReportService reportService)
    {
        _dashboardService = dashboardService;
        _reportService = reportService;
    }

    public async Task<IActionResult> Index()
    {
        var dashboard = await _dashboardService.GetDashboardAsync();
        return View(dashboard);
    }

    [HttpGet]
    public async Task<IActionResult> ExportClients()
    {
        var csvBytes = await _reportService.ExportClientsToCsvAsync();
        return File(csvBytes, "text/csv; charset=utf-8", $"clients_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
    }

    [HttpGet]
    public async Task<IActionResult> ExportEnrollments(DateTime? start, DateTime? end)
    {
        var csvBytes = await _reportService.ExportEnrollmentsToCsvAsync(start, end);
        return File(csvBytes, "text/csv; charset=utf-8", $"enrollments_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
    }

    [HttpGet]
    public async Task<IActionResult> ExportRevenue(DateTime start, DateTime end)
    {
        var csvBytes = await _reportService.ExportRevenueToCsvAsync(start, end);
        return File(csvBytes, "text/csv; charset=utf-8", $"revenue_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
    }

    [HttpGet]
    public async Task<IActionResult> ExportTrainingSessions(DateTime? start, DateTime? end)
    {
        var csvBytes = await _reportService.ExportTrainingSessionsToCsvAsync(start, end);
        return File(csvBytes, "text/csv; charset=utf-8", $"sessions_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
    }
}

