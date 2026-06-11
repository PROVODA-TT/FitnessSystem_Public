using System.Security.Claims;
using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using FitnessSystem.Infrastructure.Data;
using FitnessSystem.Models.Trainer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FitnessSystem.Areas.Trainer.Controllers;

public class ScheduleController : TrainerControllerBase
{
    private readonly FitnessDbContext _db;
    private readonly ITrainingSessionService _trainingSessionService;

    public ScheduleController(FitnessDbContext db, ITrainingSessionService trainingSessionService)
    {
        _db = db;
        _trainingSessionService = trainingSessionService;
    }

    public async Task<IActionResult> Index(DateTime? date = null)
    {
        var trainer = await GetCurrentTrainerAsync();
        if (trainer == null)
            return Forbid();

        IQueryable<FitnessSystem.Infrastructure.Entities.TrainingSession> q = _db.TrainingSessions
            .AsNoTracking()
            .Where(ts => ts.TrainerId == trainer.Id)
            .Include(ts => ts.TrainingType)
            .Include(ts => ts.Enrollments);

        if (date.HasValue)
            q = q.Where(ts => ts.Date.Date == date.Value.Date);

        var items = await q
            .OrderBy(ts => ts.Date)
            .ThenBy(ts => ts.Time)
            .Select(ts => new TrainerScheduleItemViewModel
            {
                TrainingSessionId = ts.Id,
                TrainingTypeName = ts.TrainingType.Name,
                Date = ts.Date,
                Time = ts.Time,
                Duration = ts.Duration,
                IsGroup = ts.IsGroup,
                MaxParticipants = ts.MaxParticipants,
                CurrentParticipants = ts.Enrollments.Count
            })
            .ToListAsync();

        ViewBag.SelectedDate = date;
        return View(items);
    }

    public async Task<IActionResult> Create()
    {
        var trainer = await GetCurrentTrainerAsync();
        if (trainer == null)
            return Forbid();

        await FillTrainingTypesAsync();
        await FillTrainingRoomsAsync();

        var model = new TrainerSessionFormViewModel
        {
            Date = DateTime.Today,
            Time = new TimeSpan(9, 0, 0),
            Duration = 60,
            MaxParticipants = 1
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TrainerSessionFormViewModel model)
    {
        var trainer = await GetCurrentTrainerAsync();
        if (trainer == null)
            return Forbid();

        // Валидация даты (нельзя создавать на прошедшие дни)
        if (model.Date.Date < DateTime.Today)
        {
            ModelState.AddModelError("Date", "Нельзя создать занятие на прошедшую дату.");
        }

        if (!ModelState.IsValid)
        {
            await FillTrainingTypesAsync();
            return View(model);
        }

 var dto = new CreateTrainingSessionDto
 {
 TrainingTypeId = model.TrainingTypeId,
 TrainerId = trainer.Id,
 Date = model.Date,
 Time = model.Time,
 Duration = model.Duration,
 IsGroup = model.IsGroup,
 MaxParticipants = model.IsGroup ? model.MaxParticipants : 1,
 TrainingRoomId = model.TrainingRoomId
 };

 try
 {
  await _trainingSessionService.CreateTrainingSessionAsync(dto);
  return RedirectToAction(nameof(Index), new { date = model.Date.Date });
 }
 catch (InvalidOperationException ex)
 {
  ModelState.AddModelError("", ex.Message);
  await FillTrainingTypesAsync();
  await FillTrainingRoomsAsync();
  return View(model);
 }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var trainer = await GetCurrentTrainerAsync();
        if (trainer == null)
            return Forbid();

        var session = await _trainingSessionService.GetTrainingSessionByIdAsync(id);
        if (session == null || session.TrainerId != trainer.Id)
            return NotFound();

        await FillTrainingTypesAsync();
        await FillTrainingRoomsAsync();

        var model = new TrainerSessionFormViewModel
        {
            Id = session.Id,
            TrainingTypeId = session.TrainingTypeId,
            Date = session.Date,
            Time = session.Time,
            Duration = session.Duration,
            IsGroup = session.IsGroup,
            MaxParticipants = session.MaxParticipants,
            TrainingRoomId = session.TrainingRoomId
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TrainerSessionFormViewModel model)
    {
        var trainer = await GetCurrentTrainerAsync();
        if (trainer == null)
            return Forbid();

        var existing = await _trainingSessionService.GetTrainingSessionByIdAsync(id);
        if (existing == null || existing.TrainerId != trainer.Id)
            return NotFound();

        // Валидация даты (нельзя перенести на прошедшие дни)
        if (model.Date.Date < DateTime.Today)
        {
            ModelState.AddModelError("Date", "Нельзя изменить занятие на прошедшую дату.");
        }

        if (!ModelState.IsValid)
        {
            await FillTrainingTypesAsync();
            return View(model);
        }

 var dto = new CreateTrainingSessionDto
 {
 TrainingTypeId = model.TrainingTypeId,
 TrainerId = trainer.Id,
 Date = model.Date,
 Time = model.Time,
 Duration = model.Duration,
 IsGroup = model.IsGroup,
 MaxParticipants = model.IsGroup ? model.MaxParticipants : 1,
 TrainingRoomId = model.TrainingRoomId
 };

 try
 {
  var updated = await _trainingSessionService.UpdateTrainingSessionAsync(id, dto);

  if (!updated)
   return NotFound();

  return RedirectToAction(nameof(Index), new { date = model.Date.Date });
 }
 catch (InvalidOperationException ex)
 {
  ModelState.AddModelError("", ex.Message);
  await FillTrainingTypesAsync();
  await FillTrainingRoomsAsync();
  return View(model);
 }
    }

 [HttpPost]
 [ValidateAntiForgeryToken]
 public async Task<IActionResult> Delete(int id)
 {
 var trainer = await GetCurrentTrainerAsync();
 if (trainer == null)
 return Forbid();

 var session = await _db.TrainingSessions
 .FirstOrDefaultAsync(ts => ts.Id == id && ts.TrainerId == trainer.Id);

 if (session == null)
 return NotFound();

 var hasEnrollments = await _db.Enrollments
            .AnyAsync(e => e.TrainingSessionId == id);

 if (hasEnrollments)
 {
 TempData["Error"] = "Нельзя удалить занятие с активными записями клиентов.";
 return RedirectToAction(nameof(Index));
 }

 _db.TrainingSessions.Remove(session);
 await _db.SaveChangesAsync();

 return RedirectToAction(nameof(Index));
 }

 private async Task<FitnessSystem.Infrastructure.Entities.Trainer?> GetCurrentTrainerAsync()

    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId))
            return null;

        var trainer = await _db.Trainers.AsNoTracking().FirstOrDefaultAsync(t => t.UserId == userId);
        return trainer;
    }

    private async Task FillTrainingTypesAsync()
    {
        var types = await _db.TrainingTypes.AsNoTracking().OrderBy(t => t.Name).ToListAsync();
        ViewBag.TrainingTypes = new SelectList(types, "Id", "Name");
    }

    private async Task FillTrainingRoomsAsync()
    {
        var rooms = await _db.TrainingRooms
            .AsNoTracking()
            .Where(r => r.IsActive)
            .OrderBy(r => r.Name)
            .ToListAsync();
        ViewBag.TrainingRooms = new SelectList(rooms, "Id", "Name");
    }
}
