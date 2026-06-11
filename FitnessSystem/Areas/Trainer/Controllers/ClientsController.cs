using System.Security.Claims;
using FitnessSystem.Application.DTOs;
using FitnessSystem.Infrastructure.Data;
using FitnessSystem.Models.Trainer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessSystem.Areas.Trainer.Controllers;

public class ClientsController : TrainerControllerBase
{
    private readonly FitnessDbContext _db;

    public ClientsController(FitnessDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var trainerId = await TryGetCurrentTrainerIdAsync();
        if (!trainerId.HasValue)
            return Forbid();

        var clients = await _db.Clients
            .AsNoTracking()
            .Include(c => c.User)
            .Where(c => _db.Enrollments.Any(e =>
                e.ClientId == c.Id &&
                e.TrainingSession.TrainerId == trainerId.Value))
            .OrderBy(c => c.User.FullName)
            .Select(c => new TrainerClientViewModel
            {
                ClientId = c.Id,
                FullName = c.User.FullName,
                Email = c.User.Email ?? string.Empty,
                Phone = c.Phone
            })
            .ToListAsync();

        return View(clients);
    }

    [HttpGet]
    public async Task<IActionResult> BySession(int trainingSessionId)
    {
        var trainerId = await TryGetCurrentTrainerIdAsync();
        if (!trainerId.HasValue)
            return Forbid();

        var ownsSession = await _db.TrainingSessions.AsNoTracking()
            .AnyAsync(ts => ts.Id == trainingSessionId && ts.TrainerId == trainerId.Value);
        if (!ownsSession)
            return Forbid();

        var clients = await _db.Enrollments
            .AsNoTracking()
            .Where(e => e.TrainingSessionId == trainingSessionId)
            .Include(e => e.Client)
            .ThenInclude(c => c.User)
            .OrderBy(e => e.Client.User.FullName)
            .Select(e => new TrainerClientViewModel
            {
                ClientId = e.ClientId,
                FullName = e.Client.User.FullName,
                Email = e.Client.User.Email ?? string.Empty,
                Phone = e.Client.Phone
            })
            .ToListAsync();

        ViewBag.TrainingSessionId = trainingSessionId;
        return View("Index", clients);
    }

    public async Task<IActionResult> Details(int id)
    {
        var trainerId = await TryGetCurrentTrainerIdAsync();
        if (!trainerId.HasValue)
            return Forbid();

        var client = await _db.Clients
            .AsNoTracking()
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (client == null)
            return NotFound();

        var hasRelation = await _db.Enrollments
            .AsNoTracking()
            .AnyAsync(e =>
                e.ClientId == id &&
                e.TrainingSession.TrainerId == trainerId.Value);

        if (!hasRelation)
            return Forbid();

        var enrollmentsWithTrainer = await _db.Enrollments
            .AsNoTracking()
            .Where(e =>
                e.ClientId == id &&
                e.TrainingSession.TrainerId == trainerId.Value)
            .Include(e => e.TrainingSession)
            .ThenInclude(ts => ts.TrainingType)
            .OrderByDescending(e => e.TrainingSession.Date)
            .ThenByDescending(e => e.TrainingSession.Time)
            .Select(e => new EnrollmentDto
            {
                Id = e.Id,
                ClientId = e.ClientId,
                ClientName = client.User.FullName,
                TrainingSessionId = e.TrainingSessionId,
                TrainingSessionInfo = $"{e.TrainingSession.TrainingType.Name} - {e.TrainingSession.Date:dd.MM.yyyy} {e.TrainingSession.Time:hh\\:mm}"
            })
            .ToListAsync();

        var vm = new TrainerClientDetailsViewModel
        {
            Client = new TrainerClientViewModel
            {
                ClientId = client.Id,
                FullName = client.User.FullName,
                Email = client.User.Email ?? string.Empty,
                Phone = client.Phone
            },
            EnrollmentsWithTrainer = enrollmentsWithTrainer
        };

        return View(vm);
    }

    private async Task<int?> TryGetCurrentTrainerIdAsync()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId))
            return null;

        var trainer = await _db.Trainers
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.UserId == userId);

        return trainer?.Id;
    }
}
