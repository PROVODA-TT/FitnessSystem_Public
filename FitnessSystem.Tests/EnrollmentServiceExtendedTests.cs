using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using FitnessSystem.Infrastructure.Data;
using FitnessSystem.Infrastructure.Entities;
using FitnessSystem.Infrastructure.Identity;
using FitnessSystem.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace FitnessSystem.Tests;

public class EnrollmentServiceExtendedTests : IDisposable
{
    private readonly FitnessDbContext _db;
    private readonly IUnitOfWork _unitOfWork;
    private readonly Mock<IEmailService> _emailMock;

    public EnrollmentServiceExtendedTests()
    {
        var options = new DbContextOptionsBuilder<FitnessDbContext>()
            .UseInMemoryDatabase($"enrollment-ext-tests-{Guid.NewGuid()}")
            .Options;
        _db = new FitnessDbContext(options);
        _unitOfWork = new UnitOfWork(_db);
        _emailMock = new Mock<IEmailService>();
    }

    public void Dispose() => _db.Dispose();

    private async Task<(Client client, TrainingSession session)> SeedAsync(bool isGroup = true, int maxParticipants = 10, DateTime? sessionDate = null)
    {
        var type = new TrainingType { Name = "Yoga", Description = "Desc" };
        _db.TrainingTypes.Add(type);

        var trainerUser = new ApplicationUser { FullName = "Trainer", UserName = "tr", Email = "tr@test.com" };
        _db.Users.Add(trainerUser);
        await _db.SaveChangesAsync();

        var trainer = new Trainer { UserId = trainerUser.Id, Specialization = "Spec" };
        _db.Trainers.Add(trainer);

        var clientUser = new ApplicationUser { FullName = "Client", UserName = "cl", Email = "cl@test.com" };
        _db.Users.Add(clientUser);
        await _db.SaveChangesAsync();

        var client = new Client { UserId = clientUser.Id, Phone = "123" };
        _db.Clients.Add(client);

        var session = new TrainingSession
        {
            TrainingTypeId = type.Id, TrainerId = trainer.Id,
            Date = sessionDate ?? DateTime.Today.AddDays(1),
            Time = new TimeSpan(10, 0, 0), Duration = 60,
            IsGroup = isGroup, MaxParticipants = maxParticipants
        };
        _db.TrainingSessions.Add(session);
        await _db.SaveChangesAsync();

        return (client, session);
    }

    [Fact]
    public async Task EnrollClientAsync_CreatesEnrollment()
    {
        var (client, session) = await SeedAsync();
        var service = new EnrollmentService(_unitOfWork, _emailMock.Object);

        var result = await service.EnrollClientAsync(client.Id, session.Id);

        Assert.True(result.Id > 0);
        Assert.Equal(client.Id, result.ClientId);
        Assert.Equal(session.Id, result.TrainingSessionId);
    }

    [Fact]
    public async Task EnrollClientAsync_Throws_WhenSessionEnded()
    {
        var (client, session) = await SeedAsync(sessionDate: DateTime.Today.AddDays(-1));
        var service = new EnrollmentService(_unitOfWork, _emailMock.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.EnrollClientAsync(client.Id, session.Id));
    }

    [Fact]
    public async Task CancelEnrollmentAsync_RemovesEnrollment()
    {
        var (client, session) = await SeedAsync();
        var service = new EnrollmentService(_unitOfWork, _emailMock.Object);
        var enrollment = await service.EnrollClientAsync(client.Id, session.Id);

        var result = await service.CancelEnrollmentAsync(enrollment.Id);

        Assert.True(result);
        var all = (await service.GetAllEnrollmentsAsync()).ToList();
        Assert.Empty(all);
    }

    [Fact]
    public async Task GetEnrollmentsByClientIdAsync_ReturnsClientEnrollments()
    {
        var (client, session) = await SeedAsync();
        var service = new EnrollmentService(_unitOfWork, _emailMock.Object);
        await service.EnrollClientAsync(client.Id, session.Id);

        var result = (await service.GetEnrollmentsByClientIdAsync(client.Id)).ToList();

        Assert.Single(result);
        Assert.Equal(client.Id, result[0].ClientId);
    }

    [Fact]
    public async Task GetPopularTrainingTypesAsync_ReturnsTopTypes()
    {
        var (client, session) = await SeedAsync();
        var service = new EnrollmentService(_unitOfWork, _emailMock.Object);
        await service.EnrollClientAsync(client.Id, session.Id);

        var result = await service.GetPopularTrainingTypesAsync(5);

        Assert.NotEmpty(result);
        Assert.Equal("Yoga", result[0].TrainingTypeName);
    }
}
