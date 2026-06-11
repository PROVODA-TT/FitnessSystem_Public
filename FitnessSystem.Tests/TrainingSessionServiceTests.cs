using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using FitnessSystem.Infrastructure.Data;
using FitnessSystem.Infrastructure.Entities;
using FitnessSystem.Infrastructure.Identity;
using FitnessSystem.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace FitnessSystem.Tests;

public class TrainingSessionServiceTests : IDisposable
{
    private readonly FitnessDbContext _db;
    private readonly IUnitOfWork _unitOfWork;

    public TrainingSessionServiceTests()
    {
        var options = new DbContextOptionsBuilder<FitnessDbContext>()
            .UseInMemoryDatabase($"training-session-tests-{Guid.NewGuid()}")
            .Options;
        _db = new FitnessDbContext(options);
        _unitOfWork = new UnitOfWork(_db);
    }

    public void Dispose() => _db.Dispose();

    private async Task<(Trainer trainer, TrainingType type)> SeedBaseAsync()
    {
        var user = new ApplicationUser { FullName = "Trainer", UserName = "t", Email = "t@test.com" };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var trainer = new Trainer { UserId = user.Id, Specialization = "Spec" };
        _db.Trainers.Add(trainer);

        var type = new TrainingType { Name = "Yoga", Description = "Desc" };
        _db.TrainingTypes.Add(type);
        await _db.SaveChangesAsync();

        return (trainer, type);
    }

    [Fact]
    public async Task CreateTrainingSessionAsync_CreatesSuccessfully()
    {
        var (trainer, type) = await SeedBaseAsync();
        var service = new TrainingSessionService(_unitOfWork);

        var dto = new CreateTrainingSessionDto
        {
            TrainingTypeId = type.Id,
            TrainerId = trainer.Id,
            Date = DateTime.Today.AddDays(1),
            Time = new TimeSpan(10, 0, 0),
            Duration = 60,
            IsGroup = true,
            MaxParticipants = 10
        };

        var result = await service.CreateTrainingSessionAsync(dto);

        Assert.True(result.Id > 0);
        Assert.Equal(10, result.MaxParticipants);
        Assert.False(result.IsGroup == false); // should be group
    }

    [Fact]
    public async Task CreateTrainingSessionAsync_Throws_WhenPastDate()
    {
        var (trainer, type) = await SeedBaseAsync();
        var service = new TrainingSessionService(_unitOfWork);

        var dto = new CreateTrainingSessionDto
        {
            TrainingTypeId = type.Id,
            TrainerId = trainer.Id,
            Date = DateTime.Today.AddDays(-1),
            Time = new TimeSpan(10, 0, 0),
            Duration = 60,
            IsGroup = true,
            MaxParticipants = 10
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateTrainingSessionAsync(dto));
    }

    [Fact]
    public async Task GetAllTrainingSessionsAsync_ReturnsSortedByDate()
    {
        var (trainer, type) = await SeedBaseAsync();

        _db.TrainingSessions.AddRange(
            new TrainingSession
            {
                TrainingTypeId = type.Id, TrainerId = trainer.Id,
                Date = DateTime.Today.AddDays(2), Time = new TimeSpan(10, 0, 0),
                Duration = 60, IsGroup = true, MaxParticipants = 10
            },
            new TrainingSession
            {
                TrainingTypeId = type.Id, TrainerId = trainer.Id,
                Date = DateTime.Today.AddDays(1), Time = new TimeSpan(14, 0, 0),
                Duration = 60, IsGroup = true, MaxParticipants = 10
            });
        await _db.SaveChangesAsync();

        var service = new TrainingSessionService(_unitOfWork);
        var result = (await service.GetAllTrainingSessionsAsync()).ToList();

        Assert.Equal(2, result.Count);
        Assert.True(result[0].Date <= result[1].Date);
    }

    [Fact]
    public async Task UpdateTrainingSessionAsync_ReturnsFalse_WhenNotFound()
    {
        var service = new TrainingSessionService(_unitOfWork);
        var result = await service.UpdateTrainingSessionAsync(999, new CreateTrainingSessionDto
        {
            TrainingTypeId = 1, TrainerId = 1, Date = DateTime.Today.AddDays(1),
            Time = TimeSpan.Zero, Duration = 60, IsGroup = true, MaxParticipants = 10
        });

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteTrainingSessionAsync_RemovesFromDb()
    {
        var (trainer, type) = await SeedBaseAsync();
        var session = new TrainingSession
        {
            TrainingTypeId = type.Id, TrainerId = trainer.Id,
            Date = DateTime.Today.AddDays(1), Time = new TimeSpan(10, 0, 0),
            Duration = 60, IsGroup = true, MaxParticipants = 10
        };
        _db.TrainingSessions.Add(session);
        await _db.SaveChangesAsync();

        var service = new TrainingSessionService(_unitOfWork);
        var result = await service.DeleteTrainingSessionAsync(session.Id);

        Assert.True(result);
        Assert.Empty(await _db.TrainingSessions.ToListAsync());
    }

    [Fact]
    public async Task GetTodaySessionsCountAsync_ReturnsCorrectCount()
    {
        var (trainer, type) = await SeedBaseAsync();

        _db.TrainingSessions.Add(new TrainingSession
        {
            TrainingTypeId = type.Id, TrainerId = trainer.Id,
            Date = DateTime.Today, Time = new TimeSpan(10, 0, 0),
            Duration = 60, IsGroup = true, MaxParticipants = 10
        });
        await _db.SaveChangesAsync();

        var service = new TrainingSessionService(_unitOfWork);
        var count = await service.GetTodaySessionsCountAsync();

        Assert.Equal(1, count);
    }
}
