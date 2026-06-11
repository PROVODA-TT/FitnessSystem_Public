using FitnessSystem.Infrastructure.Entities;

namespace FitnessSystem.Infrastructure.Repositories;

public interface IUnitOfWork : IDisposable
{
    IRepository<Client> Clients { get; }
    IRepository<Trainer> Trainers { get; }
    IRepository<TrainingType> TrainingTypes { get; }
    IRepository<TrainingSession> TrainingSessions { get; }
    IRepository<Enrollment> Enrollments { get; }
    IRepository<Subscription> Subscriptions { get; }
    IRepository<SubscriptionPlan> SubscriptionPlans { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
