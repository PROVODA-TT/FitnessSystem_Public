using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using FitnessSystem.Infrastructure.Data;
using FitnessSystem.Infrastructure.Entities;
using FitnessSystem.Infrastructure.Identity;
using FitnessSystem.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace FitnessSystem.Tests;

public class EnrollmentServiceTests
{
    [Fact]
    public async Task CreateEnrollmentAsync_Throws_WhenDuplicateEnrollment()
    {
        await using var db = CreateDb();
        var unitOfWork = new UnitOfWork(db);
        var (client, session) = await SeedBasicScenarioAsync(db, isGroup: true, maxParticipants: 10);

        db.Enrollments.Add(new Enrollment { ClientId = client.Id, TrainingSessionId = session.Id });
        await db.SaveChangesAsync();

        var emailServiceMock = new Mock<IEmailService>();
        var service = new EnrollmentService(unitOfWork, emailServiceMock.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateEnrollmentAsync(new CreateEnrollmentDto
            {
                ClientId = client.Id,
                TrainingSessionId = session.Id
            }));
    }

    [Fact]
    public async Task CreateEnrollmentAsync_Throws_WhenGroupSessionIsFull()
    {
        await using var db = CreateDb();
        var unitOfWork = new UnitOfWork(db);

        var (client1, session) = await SeedBasicScenarioAsync(db, isGroup: true, maxParticipants: 1);
        var client2 = await SeedSecondClientAsync(db);

        db.Enrollments.Add(new Enrollment { ClientId = client1.Id, TrainingSessionId = session.Id });
        await db.SaveChangesAsync();

        var emailServiceMock = new Mock<IEmailService>();
        var service = new EnrollmentService(unitOfWork, emailServiceMock.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateEnrollmentAsync(new CreateEnrollmentDto
            {
                ClientId = client2.Id,
                TrainingSessionId = session.Id
            }));
    }

    private static FitnessDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<FitnessDbContext>()
            .UseInMemoryDatabase($"fitness-tests-{Guid.NewGuid()}")
            .Options;

        return new FitnessDbContext(options);
    }

    private static async Task<(Client client, TrainingSession session)> SeedBasicScenarioAsync(
        FitnessDbContext db,
        bool isGroup,
        int maxParticipants)
    {
        var trainingType = new TrainingType { Name = "Yoga", Description = "Desc" };
        db.TrainingTypes.Add(trainingType);

        var trainerUser = new ApplicationUser { FullName = "Trainer", UserName = "trainer", Email = "trainer@test.local" };
        db.Users.Add(trainerUser);
        await db.SaveChangesAsync();

        var trainer = new Trainer { UserId = trainerUser.Id, Specialization = "Spec" };
        db.Trainers.Add(trainer);

        var clientUser = new ApplicationUser { FullName = "Client", UserName = "client", Email = "client@test.local" };
        db.Users.Add(clientUser);
        await db.SaveChangesAsync();

        var client = new Client { UserId = clientUser.Id, Phone = "123" };
        db.Clients.Add(client);

        await db.SaveChangesAsync();

        var session = new TrainingSession
        {
            TrainingTypeId = trainingType.Id,
            TrainerId = trainer.Id,
            Date = DateTime.Today,
            Time = new TimeSpan(10, 0, 0),
            Duration = 60,
            IsGroup = isGroup,
            MaxParticipants = maxParticipants
        };

        db.TrainingSessions.Add(session);
        await db.SaveChangesAsync();

        return (client, session);
    }

    private static async Task<Client> SeedSecondClientAsync(FitnessDbContext db)
    {
        var clientUser = new ApplicationUser { FullName = "Client2", UserName = "client2", Email = "client2@test.local" };
        db.Users.Add(clientUser);
        await db.SaveChangesAsync();

        var client = new Client { UserId = clientUser.Id, Phone = "456" };
        db.Clients.Add(client);
        await db.SaveChangesAsync();

        return client;
    }
}
