using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Areas.Admin.Controllers;

/// <summary>
/// Контроллер для работы с тренерами (админка)
/// </summary>
public class TrainersController : AdminControllerBase
{
    private readonly ITrainerService _trainerService;

    public TrainersController(ITrainerService trainerService)
    {
        _trainerService = trainerService;
    }

 public async Task<IActionResult> Index()
 {
 var trainers = await _trainerService.GetAllTrainersAsync();
 return View(trainers);
 }

 public async Task<IActionResult> Details(int? id)
 {
 if (id == null)
 return NotFound();

 var trainer = await _trainerService.GetTrainerByIdAsync(id.Value);
 if (trainer == null)
 return NotFound();

 return View(trainer);
 }

 public IActionResult Create()
 {
 return View();
 }

 [HttpPost]
 [ValidateAntiForgeryToken]
 public async Task<IActionResult> Create(CreateTrainerDto dto)
 {
 if (!ModelState.IsValid)
 return View(dto);

 await _trainerService.CreateTrainerAsync(dto);
 return RedirectToAction(nameof(Index));
 }

 public async Task<IActionResult> Edit(int? id)
 {
 if (id == null)
 return NotFound();

 var trainer = await _trainerService.GetTrainerByIdAsync(id.Value);
 if (trainer == null)
 return NotFound();

 var dto = new CreateTrainerDto
 {
 FullName = trainer.FullName,
 Email = trainer.Email,
 Specialization = trainer.Specialization
 };

 return View(dto);
 }

 [HttpPost]
 [ValidateAntiForgeryToken]
 public async Task<IActionResult> Edit(int id, CreateTrainerDto dto)
 {
 if (!ModelState.IsValid)
 return View(dto);

 var result = await _trainerService.UpdateTrainerAsync(id, dto);
 if (!result)
 return NotFound();

 return RedirectToAction(nameof(Index));
 }

 public async Task<IActionResult> Delete(int? id)
 {
 if (id == null)
 return NotFound();

 var trainer = await _trainerService.GetTrainerByIdAsync(id.Value);
 if (trainer == null)
 return NotFound();

 return View(trainer);
 }


    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _trainerService.DeleteTrainerAsync(id);
        return RedirectToAction(nameof(Index));
    }
}

