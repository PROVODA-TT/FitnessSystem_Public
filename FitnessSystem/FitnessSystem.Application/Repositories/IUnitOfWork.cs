namespace FitnessSystem.Application.Repositories;

public interface IUnitOfWork : IDisposable
{
    IRepository<Infrastructure.Entities.Client> Clients { get; }
    IRepository<Infrastructure.Entities.Trainer> Trainers { get; }
    IRepository<Infrastructure.Entities.TrainingType> TrainingTypes { get; }
    IRepository<Infrastructure.Entities.TrainingSession> TrainingSessions { get; }
    IRepository<Infrastructure.Entities.Enrollment> Enrollments { get; }
    IRepository<Infrastructure.Entities.Subscription> Subscriptions { get; }
    IRepository<Infrastructure.Entities.SubscriptionPlan> SubscriptionPlans { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
