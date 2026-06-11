using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FitnessSystem.Areas.Admin.Controllers;

/// <summary>
/// Контроллер для работы с записями на тренировки (админка)
/// </summary>
public class EnrollmentsController : AdminControllerBase
{
    private readonly IEnrollmentService _enrollmentService;
    private readonly IClientService _clientService;
    private readonly ITrainingSessionService _trainingSessionService;

    public EnrollmentsController(
        IEnrollmentService enrollmentService,
        IClientService clientService,
        ITrainingSessionService trainingSessionService)
    {
        _enrollmentService = enrollmentService;
        _clientService = clientService;
        _trainingSessionService = trainingSessionService;
    }

 public async Task<IActionResult> Index()
 {
 var enrollments = await _enrollmentService.GetAllEnrollmentsAsync();
 return View(enrollments);
 }

 public async Task<IActionResult> Details(int? id)
 {
 if (id == null)
 return NotFound();

 var enrollment = await _enrollmentService.GetEnrollmentByIdAsync(id.Value);
 if (enrollment == null)
 return NotFound();

 return View(enrollment);
 }

 public async Task<IActionResult> Create(int? trainingSessionId)
 {
 await PopulateSelectsAsync(trainingSessionId);
 return View();
 }

 [HttpPost]
 [ValidateAntiForgeryToken]
 public async Task<IActionResult> Create(CreateEnrollmentDto dto)
 {
 if (ModelState.IsValid)
 {
 try
 {
 await _enrollmentService.CreateEnrollmentAsync(dto);
 return RedirectToAction(nameof(Index));
 }
 catch (InvalidOperationException ex)
 {
 ModelState.AddModelError("", ex.Message);
 }
 catch (Exception ex)
 {
 ModelState.AddModelError("", ex.Message);
 }
 }

 await PopulateSelectsAsync(null);
 return View(dto);
 }

 public async Task<IActionResult> Delete(int? id)
 {
 if (id == null)
 return NotFound();

 var enrollment = await _enrollmentService.GetEnrollmentByIdAsync(id.Value);
 if (enrollment == null)
 return NotFound();

 return View(enrollment);
 }


    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _enrollmentService.DeleteEnrollmentAsync(id);
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateSelectsAsync(int? trainingSessionId)
    {
        var clients = await _clientService.GetAllClientsAsync();
        var trainingSessions = await _trainingSessionService.GetAllTrainingSessionsAsync();

        // Фильтруем только будущие тренировки (не завершенные)
        var now = DateTime.Now;
        var upcomingTrainingSessions = trainingSessions
            .Where(ts =>
            {
                var sessionEndDateTime = ts.Date.Add(ts.Time).AddMinutes(ts.Duration);
                return sessionEndDateTime > now;
            })
            .OrderBy(ts => ts.Date)
            .ThenBy(ts => ts.Time)
            .ToList();

        ViewBag.Clients = new SelectList(clients, "Id", "FullName");
        ViewBag.TrainingSessions = new SelectList(
            upcomingTrainingSessions.Select(ts => new
            {
                Id = ts.Id,
                Name = $"{ts.TrainingTypeName} - {ts.Date:dd.MM.yyyy} {ts.Time:hh\\:mm}"
            }),
            "Id",
            "Name"
        );

        ViewBag.SelectedTrainingSessionId = trainingSessionId;
    }
}

