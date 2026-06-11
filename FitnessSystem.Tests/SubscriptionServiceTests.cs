using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using FitnessSystem.Infrastructure.Data;
using FitnessSystem.Infrastructure.Entities;
using FitnessSystem.Infrastructure.Identity;
using FitnessSystem.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace FitnessSystem.Tests;

public class SubscriptionServiceTests : IDisposable
{
    private readonly FitnessDbContext _db;
    private readonly IUnitOfWork _unitOfWork;
    private readonly Mock<IEmailService> _emailMock;

    public SubscriptionServiceTests()
    {
        var options = new DbContextOptionsBuilder<FitnessDbContext>()
            .UseInMemoryDatabase($"subscription-tests-{Guid.NewGuid()}")
            .Options;
        _db = new FitnessDbContext(options);
        _unitOfWork = new UnitOfWork(_db);
        _emailMock = new Mock<IEmailService>();
    }

    public void Dispose() => _db.Dispose();

    private async Task<Client> SeedClientAsync()
    {
        var user = new ApplicationUser { FullName = "Client", UserName = "c", Email = "c@test.com" };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var client = new Client { UserId = user.Id, Phone = "123" };
        _db.Clients.Add(client);
        await _db.SaveChangesAsync();
        return client;
    }

    private async Task<SubscriptionPlan> SeedPlanAsync(string name = "Basic", int visits = 8, int days = 30, decimal price = 5000)
    {
        var plan = new SubscriptionPlan
        {
            Name = name, Description = "Desc",
            IncludedVisits = visits, DurationDays = days,
            AllowGroupTrainings = true, AllowIndividualTrainings = true,
            Price = price
        };
        _db.SubscriptionPlans.Add(plan);
        await _db.SaveChangesAsync();
        return plan;
    }

    [Fact]
    public async Task GetAllPlansAsync_ReturnsAllPlans()
    {
        await SeedPlanAsync("Plan A", 4, 30, 3000);
        await SeedPlanAsync("Plan B", 8, 30, 6000);

        var service = new SubscriptionService(_unitOfWork, _emailMock.Object);
        var result = (await service.GetAllPlansAsync()).ToList();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task PurchaseSubscriptionAsync_CreatesSubscription()
    {
        var client = await SeedClientAsync();
        var plan = await SeedPlanAsync();

        var service = new SubscriptionService(_unitOfWork, _emailMock.Object);
        var result = await service.PurchaseSubscriptionAsync(client.Id, plan.Id);

        Assert.True(result.Id > 0);
        Assert.Equal(8, result.RemainingVisits);
        Assert.True(result.IsActive);
        Assert.Equal(DateTime.Today, result.StartDate);
    }

    [Fact]
    public async Task PurchaseSubscriptionAsync_Throws_WhenClientNotFound()
    {
        var plan = await SeedPlanAsync();
        var service = new SubscriptionService(_unitOfWork, _emailMock.Object);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.PurchaseSubscriptionAsync(999, plan.Id));
    }

    [Fact]
    public async Task PurchaseSubscriptionAsync_Throws_WhenPlanNotFound()
    {
        var client = await SeedClientAsync();
        var service = new SubscriptionService(_unitOfWork, _emailMock.Object);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.PurchaseSubscriptionAsync(client.Id, 999));
    }

    [Fact]
    public async Task GetTotalRevenueAsync_SumsAllPlanPrices()
    {
        var client = await SeedClientAsync();
        var plan1 = await SeedPlanAsync("A", 4, 30, 3000);
        var plan2 = await SeedPlanAsync("B", 8, 30, 6000);

        var service = new SubscriptionService(_unitOfWork, _emailMock.Object);
        await service.PurchaseSubscriptionAsync(client.Id, plan1.Id);
        await service.PurchaseSubscriptionAsync(client.Id, plan2.Id);

        var revenue = await service.GetTotalRevenueAsync();
        Assert.Equal(9000m, revenue);
    }

    [Fact]
    public async Task GetActiveSubscriptionInfoAsync_ReturnsNull_WhenNoSubscription()
    {
        var client = await SeedClientAsync();
        var service = new SubscriptionService(_unitOfWork, _emailMock.Object);

        var result = await service.GetActiveSubscriptionInfoAsync(client.Id);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetActiveSubscriptionInfoAsync_ReturnsInfo_WhenActive()
    {
        var client = await SeedClientAsync();
        var plan = await SeedPlanAsync();

        var service = new SubscriptionService(_unitOfWork, _emailMock.Object);
        await service.PurchaseSubscriptionAsync(client.Id, plan.Id);

        var result = await service.GetActiveSubscriptionInfoAsync(client.Id);

        Assert.NotNull(result);
        Assert.Equal(8, result!.RemainingVisits);
        Assert.Equal("Basic", result.PlanName);
    }
}
