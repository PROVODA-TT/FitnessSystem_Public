using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using FitnessSystem.Infrastructure.Data;
using FitnessSystem.Infrastructure.Entities;
using FitnessSystem.Infrastructure.Identity;
using FitnessSystem.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace FitnessSystem.Tests;

public class TrainingTypeServiceTests : IDisposable
{
    private readonly FitnessDbContext _db;
    private readonly IUnitOfWork _unitOfWork;

    public TrainingTypeServiceTests()
    {
        var options = new DbContextOptionsBuilder<FitnessDbContext>()
            .UseInMemoryDatabase($"training-type-tests-{Guid.NewGuid()}")
            .Options;
        _db = new FitnessDbContext(options);
        _unitOfWork = new UnitOfWork(_db);
    }

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task CreateTrainingTypeAsync_AddsToDb()
    {
        var service = new TrainingTypeService(_unitOfWork);
        var dto = new CreateTrainingTypeDto { Name = "Йога", Description = "Описание" };

        var result = await service.CreateTrainingTypeAsync(dto);

        Assert.Equal("Йога", result.Name);
        Assert.True(result.Id > 0);
        Assert.Single(await _db.TrainingTypes.ToListAsync());
    }

    [Fact]
    public async Task GetAllTrainingTypesAsync_ReturnsAll()
    {
        _db.TrainingTypes.AddRange(
            new TrainingType { Name = "Йога", Description = "Desc1" },
            new TrainingType { Name = "Кардио", Description = "Desc2" });
        await _db.SaveChangesAsync();

        var service = new TrainingTypeService(_unitOfWork);
        var result = (await service.GetAllTrainingTypesAsync()).ToList();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetTrainingTypeByIdAsync_ReturnsCorrectType()
    {
        var type = new TrainingType { Name = "Пилатес", Description = "Desc" };
        _db.TrainingTypes.Add(type);
        await _db.SaveChangesAsync();

        var service = new TrainingTypeService(_unitOfWork);
        var result = await service.GetTrainingTypeByIdAsync(type.Id);

        Assert.NotNull(result);
        Assert.Equal("Пилатес", result!.Name);
    }

    [Fact]
    public async Task GetTrainingTypeByIdAsync_ReturnsNull_WhenNotFound()
    {
        var service = new TrainingTypeService(_unitOfWork);
        var result = await service.GetTrainingTypeByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateTrainingTypeAsync_UpdatesFields()
    {
        var type = new TrainingType { Name = "Old", Description = "Old desc" };
        _db.TrainingTypes.Add(type);
        await _db.SaveChangesAsync();

        var service = new TrainingTypeService(_unitOfWork);
        var result = await service.UpdateTrainingTypeAsync(type.Id, new CreateTrainingTypeDto { Name = "New", Description = "New desc" });

        Assert.True(result);
        var updated = await _db.TrainingTypes.FindAsync(type.Id);
        Assert.Equal("New", updated!.Name);
    }

    [Fact]
    public async Task UpdateTrainingTypeAsync_ReturnsFalse_WhenNotFound()
    {
        var service = new TrainingTypeService(_unitOfWork);
        var result = await service.UpdateTrainingTypeAsync(999, new CreateTrainingTypeDto { Name = "X", Description = "Y" });

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteTrainingTypeAsync_RemovesFromDb()
    {
        var type = new TrainingType { Name = "ToDelete", Description = "Desc" };
        _db.TrainingTypes.Add(type);
        await _db.SaveChangesAsync();

        var service = new TrainingTypeService(_unitOfWork);
        var result = await service.DeleteTrainingTypeAsync(type.Id);

        Assert.True(result);
        Assert.Empty(await _db.TrainingTypes.ToListAsync());
    }

    [Fact]
    public async Task DeleteTrainingTypeAsync_ReturnsFalse_WhenNotFound()
    {
        var service = new TrainingTypeService(_unitOfWork);
        var result = await service.DeleteTrainingTypeAsync(999);

        Assert.False(result);
    }
}
