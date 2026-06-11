using FitnessSystem.Infrastructure.Data;

namespace FitnessSystem.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly FitnessDbContext _context;

    private IRepository<Entities.Client>? _clients;
    private IRepository<Entities.Trainer>? _trainers;
    private IRepository<Entities.TrainingType>? _trainingTypes;
    private IRepository<Entities.TrainingSession>? _trainingSessions;
    private IRepository<Entities.Enrollment>? _enrollments;
    private IRepository<Entities.Subscription>? _subscriptions;
    private IRepository<Entities.SubscriptionPlan>? _subscriptionPlans;

    public UnitOfWork(FitnessDbContext context)
    {
        _context = context;
    }

    public IRepository<Entities.Client> Clients =>
        _clients ??= new Repository<Entities.Client>(_context);

    public IRepository<Entities.Trainer> Trainers =>
        _trainers ??= new Repository<Entities.Trainer>(_context);

    public IRepository<Entities.TrainingType> TrainingTypes =>
        _trainingTypes ??= new Repository<Entities.TrainingType>(_context);

    public IRepository<Entities.TrainingSession> TrainingSessions =>
        _trainingSessions ??= new Repository<Entities.TrainingSession>(_context);

    public IRepository<Entities.Enrollment> Enrollments =>
        _enrollments ??= new Repository<Entities.Enrollment>(_context);

    public IRepository<Entities.Subscription> Subscriptions =>
        _subscriptions ??= new Repository<Entities.Subscription>(_context);

    public IRepository<Entities.SubscriptionPlan> SubscriptionPlans =>
        _subscriptionPlans ??= new Repository<Entities.SubscriptionPlan>(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
