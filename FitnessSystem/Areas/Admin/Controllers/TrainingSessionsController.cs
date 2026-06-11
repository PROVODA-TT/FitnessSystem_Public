using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using FitnessSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FitnessSystem.Areas.Admin.Controllers;

/// <summary>
/// Контроллер для работы с тренировочными занятиями (админка)
/// </summary>
public class TrainingSessionsController : AdminControllerBase
{
    private readonly ITrainingSessionService _trainingSessionService;
    private readonly ITrainingTypeService _trainingTypeService;
    private readonly ITrainerService _trainerService;
    private readonly FitnessDbContext _context;

    public TrainingSessionsController(
        ITrainingSessionService trainingSessionService,
        ITrainingTypeService trainingTypeService,
        ITrainerService trainerService,
        FitnessDbContext context)
    {
        _trainingSessionService = trainingSessionService;
        _trainingTypeService = trainingTypeService;
        _trainerService = trainerService;
        _context = context;
    }

 public async Task<IActionResult> Index(DateTime? date)
 {
 IEnumerable<TrainingSessionDto> sessions;

 if (date.HasValue)
 sessions = await _trainingSessionService.GetTrainingSessionsByDateAsync(date.Value);
 else
 sessions = await _trainingSessionService.GetAllTrainingSessionsAsync();

 ViewBag.SelectedDate = date;
 return View(sessions);
 }


 public async Task<IActionResult> Details(int? id)
 {
 if (id == null)
 return NotFound();

 var trainingSession = await _trainingSessionService.GetTrainingSessionByIdAsync(id.Value);
 if (trainingSession == null)
 return NotFound();

 return View(trainingSession);
 }

 public async Task<IActionResult> SessionStats(int? id)
 {
 if (id == null)
 return NotFound();

 var trainingSession = await _trainingSessionService.GetTrainingSessionByIdAsync(id.Value);
 if (trainingSession == null)
 return NotFound();

 // Получаем записанных клиентов
 var enrollments = await _trainingSessionService.GetEnrollmentsBySessionIdAsync(id.Value);

 ViewBag.Enrollments = enrollments;
 return View("SessionStats", trainingSession);
 }

 public async Task<IActionResult> Stats()
 {
 // Общая статистика по всем тренировкам
 var allSessions = await _trainingSessionService.GetAllTrainingSessionsAsync();
 var totalEnrollments = 0;

 foreach (var session in allSessions)
 {
 var enrollments = await _trainingSessionService.GetEnrollmentsBySessionIdAsync(session.Id);
 totalEnrollments += enrollments.Count();
 }

 var model = new
 {
 TotalSessions = allSessions.Count(),
 TotalEnrollments = totalEnrollments,
 TotalParticipants = allSessions.Sum(s => s.CurrentParticipants),
 Sessions = allSessions
 };

 return View(model);
 }


 public async Task<IActionResult> Create()
 {
 await PopulateSelectsAsync();
 return View();
 }


 [HttpPost]
 [ValidateAntiForgeryToken]
 public async Task<IActionResult> Create(CreateTrainingSessionDto dto)
 {
     // Валидация времени (9:00 - 21:00)
     if (dto.Time.Hours < 9 || dto.Time.Hours >= 21)
     {
         ModelState.AddModelError("Time", "Тренировки проводятся с 9:00 до 21:00");
     }

     // Валидация даты (нельзя создавать на прошедшие дни)
     if (dto.Date.Date < DateTime.Today)
     {
         ModelState.AddModelError("Date", "Нельзя создать занятие на прошедшую дату.");
     }

     if (!ModelState.IsValid)
     {
         await PopulateSelectsAsync();
         return View(dto);
     }

     try
     {
         await _trainingSessionService.CreateTrainingSessionAsync(dto);
         return RedirectToAction(nameof(Index));
     }
     catch (InvalidOperationException ex)
     {
         ModelState.AddModelError("", ex.Message);
         await PopulateSelectsAsync();
         return View(dto);
     }
 }


 public async Task<IActionResult> Edit(int? id)
 {
 if (id == null)
 return NotFound();

 var trainingSession = await _trainingSessionService.GetTrainingSessionByIdAsync(id.Value);
 if (trainingSession == null)
 return NotFound();

 var dto = new CreateTrainingSessionDto
 {
 TrainingTypeId = trainingSession.TrainingTypeId,
 TrainerId = trainingSession.TrainerId,
 Date = trainingSession.Date,
 Time = trainingSession.Time,
 Duration = trainingSession.Duration,
 IsGroup = trainingSession.IsGroup,
 MaxParticipants = trainingSession.MaxParticipants,
 TrainingRoomId = trainingSession.TrainingRoomId
 };

 await PopulateSelectsAsync();
 return View(dto);
 }


 [HttpPost]
 [ValidateAntiForgeryToken]
 public async Task<IActionResult> Edit(int id, CreateTrainingSessionDto dto)
 {
     // Валидация времени (9:00 - 21:00)
     if (dto.Time.Hours < 9 || dto.Time.Hours >= 21)
     {
         ModelState.AddModelError("Time", "Тренировки проводятся с 9:00 до 21:00");
     }

     // Валидация даты (нельзя перенести на прошедшие дни)
     if (dto.Date.Date < DateTime.Today)
     {
         ModelState.AddModelError("Date", "Нельзя изменить занятие на прошедшую дату.");
     }

     if (!ModelState.IsValid)
     {
         await PopulateSelectsAsync();
         return View(dto);
     }

     try
     {
         var result = await _trainingSessionService.UpdateTrainingSessionAsync(id, dto);
         if (!result)
             return NotFound();

         return RedirectToAction(nameof(Index));
     }
     catch (InvalidOperationException ex)
     {
         ModelState.AddModelError("", ex.Message);
         await PopulateSelectsAsync();
         return View(dto);
     }
 }


 public async Task<IActionResult> Delete(int? id)
 {
 if (id == null)
 return NotFound();

 var trainingSession = await _trainingSessionService.GetTrainingSessionByIdAsync(id.Value);
 if (trainingSession == null)
 return NotFound();

 return View(trainingSession);
 }


    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _trainingSessionService.DeleteTrainingSessionAsync(id);
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateSelectsAsync()
    {
        var trainingTypes = await _trainingTypeService.GetAllTrainingTypesAsync();
        var trainers = await _trainerService.GetAllTrainersAsync();
        var trainingRooms = await _context.TrainingRooms
            .Where(r => r.IsActive)
            .OrderBy(r => r.Name)
            .ToListAsync();

        ViewBag.TrainingTypes = new SelectList(trainingTypes, "Id", "Name");
        ViewBag.Trainers = new SelectList(trainers, "Id", "FullName");
        ViewBag.TrainingRooms = new SelectList(trainingRooms, "Id", "Name");
    }
}

