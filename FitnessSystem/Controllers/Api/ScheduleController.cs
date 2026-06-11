using FitnessSystem.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Controllers.Api;

[ApiController]
[Route("api/schedule")]
[Authorize]
public class ScheduleController : ControllerBase
{
    private readonly ITrainingSessionService _trainingSessionService;

    public ScheduleController(ITrainingSessionService trainingSessionService)
    {
        _trainingSessionService = trainingSessionService;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] DateTime? date = null)
    {
        var sessions = date.HasValue
            ? await _trainingSessionService.GetTrainingSessionsByDateAsync(date.Value)
            : await _trainingSessionService.GetAllTrainingSessionsAsync();

        return Ok(sessions);
    }
}

