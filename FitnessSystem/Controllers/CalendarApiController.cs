using FitnessSystem.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitnessSystem.Controllers;

[Route("api/calendar")]
[ApiController]
[Authorize]
public class CalendarApiController : ControllerBase
{
    private readonly ITrainingSessionService _trainingSessionService;
    private readonly ITrainerService _trainerService;

    public CalendarApiController(
        ITrainingSessionService trainingSessionService,
        ITrainerService trainerService)
    {
        _trainingSessionService = trainingSessionService;
        _trainerService = trainerService;
    }

    /// <summary>
    /// Получает события календаря для FullCalendar.js
    /// </summary>
    [HttpGet("events")]
    public async Task<IActionResult> GetEvents([FromQuery] DateTime? start, [FromQuery] DateTime? end, [FromQuery] int? trainerId)
    {
        // Если даты не указаны, берём текущий месяц
        if (!start.HasValue)
            start = DateTime.Today.AddMonths(-1);
        if (!end.HasValue)
            end = DateTime.Today.AddMonths(2);

        // Для тренера ограничиваем только его занятиями
        if (User.IsInRole("Trainer") && !trainerId.HasValue)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdStr, out var userId))
            {
                var trainer = await _trainerService.GetTrainerByUserIdAsync(userId);
                if (trainer != null)
                    trainerId = trainer.Id;
            }
        }

        var events = await _trainingSessionService.GetCalendarEventsAsync(start, end, trainerId);
        return Ok(events);
    }
}
