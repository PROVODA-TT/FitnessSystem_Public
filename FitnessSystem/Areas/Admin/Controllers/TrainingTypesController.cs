using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Areas.Admin.Controllers;

/// <summary>
/// Контроллер для работы с типами тренировок (админка)
/// </summary>
public class TrainingTypesController : AdminControllerBase
{
    private readonly ITrainingTypeService _trainingTypeService;

    public TrainingTypesController(ITrainingTypeService trainingTypeService)
    {
        _trainingTypeService = trainingTypeService;
    }

 public async Task<IActionResult> Index()
 {
 var trainingTypes = await _trainingTypeService.GetAllTrainingTypesAsync();
 return View(trainingTypes);
 }

 public async Task<IActionResult> Details(int? id)
 {
 if (id == null)
 return NotFound();

 var trainingType = await _trainingTypeService.GetTrainingTypeByIdAsync(id.Value);
 if (trainingType == null)
 return NotFound();

 return View(trainingType);
 }

 public IActionResult Create()
 {
 return View();
 }

 [HttpPost]
 [ValidateAntiForgeryToken]
 public async Task<IActionResult> Create(CreateTrainingTypeDto dto)
 {
 if (!ModelState.IsValid)
 return View(dto);

 await _trainingTypeService.CreateTrainingTypeAsync(dto);
 return RedirectToAction(nameof(Index));
 }

 public async Task<IActionResult> Edit(int? id)
 {
 if (id == null)
 return NotFound();

 var trainingType = await _trainingTypeService.GetTrainingTypeByIdAsync(id.Value);
 if (trainingType == null)
 return NotFound();

 var dto = new CreateTrainingTypeDto
 {
 Name = trainingType.Name,
 Description = trainingType.Description
 };

 return View(dto);
 }

 [HttpPost]
 [ValidateAntiForgeryToken]
 public async Task<IActionResult> Edit(int id, CreateTrainingTypeDto dto)
 {
 if (!ModelState.IsValid)
 return View(dto);

 var result = await _trainingTypeService.UpdateTrainingTypeAsync(id, dto);
 if (!result)
 return NotFound();

 return RedirectToAction(nameof(Index));
 }

 public async Task<IActionResult> Delete(int? id)
 {
 if (id == null)
 return NotFound();

 var trainingType = await _trainingTypeService.GetTrainingTypeByIdAsync(id.Value);
 if (trainingType == null)
 return NotFound();

 return View(trainingType);
 }


    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _trainingTypeService.DeleteTrainingTypeAsync(id);
        return RedirectToAction(nameof(Index));
    }
}

