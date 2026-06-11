using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using FitnessSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FitnessSystem.Areas.Admin.Controllers
{
    public class WeekTemplatesController : AdminControllerBase
    {
        private readonly ITrainingSessionService _trainingSessionService;
        private readonly ITrainingTypeService _trainingTypeService;
        private readonly ITrainerService _trainerService;
        private readonly FitnessDbContext _context;

        public WeekTemplatesController(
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

        public async Task<IActionResult> Index()
        {
            await PopulateSelectsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WeekTemplateDto dto)
        {
            // Валидация времени (9:00 - 21:00)
            if (dto.Time.Hours < 9 || dto.Time.Hours >= 21)
            {
                ModelState.AddModelError("Time", "Тренировки проводятся с 9:00 до 21:00");
            }

            // Валидация периода
            if (dto.EndDate < dto.StartDate)
            {
                ModelState.AddModelError("EndDate", "Конечная дата должна быть позже начальной");
            }

            // Нельзя создавать занятия на прошедшие даты
            if (dto.StartDate.Date < DateTime.Today)
            {
                ModelState.AddModelError("StartDate", "Нельзя создавать занятия на прошедшие даты.");
            }

            // Проверка выбранных дней недели
            if (!dto.Monday && !dto.Tuesday && !dto.Wednesday && !dto.Thursday && 
                !dto.Friday && !dto.Saturday && !dto.Sunday)
            {
                ModelState.AddModelError("", "Выберите хотя бы один день недели");
            }

            if (!ModelState.IsValid)
            {
                await PopulateSelectsAsync();
                return View("Index", dto);
            }

            var daysOfWeek = new[]
            {
                dto.Monday,
                dto.Tuesday,
                dto.Wednesday,
                dto.Thursday,
                dto.Friday,
                dto.Saturday,
                dto.Sunday
            };

            int createdCount = 0;
            var currentDate = dto.StartDate.Date;
            var endDate = dto.EndDate.Date;

            while (currentDate <= endDate)
            {
                int dayIndex = (int)currentDate.DayOfWeek;
                // В C# DayOfWeek: Sunday=0, Monday=1... Но у нас Monday=0 в массиве
                int arrayIndex = dayIndex == 0 ? 6 : dayIndex - 1;

                if (daysOfWeek[arrayIndex])
                {
                    var sessionDto = new CreateTrainingSessionDto
                    {
                        TrainingTypeId = dto.TrainingTypeId,
                        TrainerId = dto.TrainerId,
                        TrainingRoomId = dto.TrainingRoomId,
                        Date = currentDate,
                        Time = dto.Time,
                        Duration = dto.Duration,
                        IsGroup = dto.IsGroup,
                        MaxParticipants = dto.MaxParticipants
                    };

                    try
                    {
                        await _trainingSessionService.CreateTrainingSessionAsync(sessionDto);
                        createdCount++;
                    }
                    catch (InvalidOperationException)
                    {
                        // Пропускаем занятия на прошедшие даты
                    }
                }

                currentDate = currentDate.AddDays(1);
            }

            TempData["SuccessMessage"] = $"Создано {createdCount} тренировок по шаблону.";
            return RedirectToAction("Index", "TrainingSessions");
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
}
