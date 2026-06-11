using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Areas.Client.Controllers;

public class ScheduleController : ClientControllerBase
{
    private readonly ITrainingSessionService _trainingSessionService;
    private readonly IEnrollmentService _enrollmentService;
    private readonly IClientService _clientService;

    public ScheduleController(
        ITrainingSessionService trainingSessionService,
        IEnrollmentService enrollmentService,
        IClientService clientService)
    {
        _trainingSessionService = trainingSessionService;
        _enrollmentService = enrollmentService;
        _clientService = clientService;
    }

    public async Task<IActionResult> Index()
    {
        var sessions = await _trainingSessionService.GetAllTrainingSessionsAsync();
        
        // Фильтруем только будущие тренировки (не завершенные)
        var now = DateTime.Now;
        var upcomingSessions = sessions
            .Where(s =>
            {
                var sessionEndDateTime = s.Date.Add(s.Time).AddMinutes(s.Duration);
                return sessionEndDateTime > now;
            })
            .OrderBy(s => s.Date)
            .ThenBy(s => s.Time)
            .ToList();

        return View(upcomingSessions);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Enroll(int id)
    {
        var userId = GetCurrentUserId();
        var client = await _clientService.GetClientByUserIdAsync(userId);
        
        if (client == null)
        {
            TempData["Error"] = "Клиент не найден.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            await _enrollmentService.EnrollClientAsync(client.Id, id);
            TempData["Success"] = "Вы успешно записаны на тренировку!";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = GetCurrentUserId();
        var client = await _clientService.GetClientByUserIdAsync(userId);
        
        if (client == null)
        {
            TempData["Error"] = "Клиент не найден.";
            return RedirectToAction("Index", "MyEnrollments");
        }

        try
        {
            await _enrollmentService.CancelEnrollmentByClientAndSessionAsync(client.Id, id);
            TempData["Success"] = "Запись отменена.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction("Index", "MyEnrollments");
    }

    [HttpGet]
    public async Task<IActionResult> GetEvents(DateTime? start, DateTime? end)
    {
        var events = await _trainingSessionService.GetCalendarEventsAsync(start, end, null);
        return Ok(events);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EnrollAjax(int id)
    {
        try
        {
            var userId = GetCurrentUserId();
            var client = await _clientService.GetClientByUserIdAsync(userId);

            if (client == null)
                return BadRequest(new { success = false, message = "Клиент не найден." });

            await _enrollmentService.EnrollClientAsync(client.Id, id);
            return Ok(new { success = true, message = "Вы успешно записаны на тренировку!" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelAjax(int id)
    {
        try
        {
            var userId = GetCurrentUserId();
            var client = await _clientService.GetClientByUserIdAsync(userId);

            if (client == null)
                return BadRequest(new { success = false, message = "Клиент не найден." });

            await _enrollmentService.CancelEnrollmentByClientAndSessionAsync(client.Id, id);
            return Ok(new { success = true, message = "Запись отменена." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }
}
