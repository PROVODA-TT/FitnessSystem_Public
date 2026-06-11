using FitnessSystem.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Areas.Client.Controllers;

public class MyEnrollmentsController : ClientControllerBase
{
    private readonly IEnrollmentService _enrollmentService;
    private readonly IClientService _clientService;

    public MyEnrollmentsController(
        IEnrollmentService enrollmentService,
        IClientService clientService)
    {
        _enrollmentService = enrollmentService;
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

        var enrollments = await _enrollmentService.GetEnrollmentsByClientIdAsync(client.Id);
        
        // Сортируем по дате
        var sortedEnrollments = enrollments
            .OrderByDescending(e => e.TrainingSessionDate)
            .ToList();

        return View(sortedEnrollments);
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
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = "Ошибка: " + ex.Message });
        }
    }
}
    
