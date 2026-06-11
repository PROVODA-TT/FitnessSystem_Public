using Microsoft.EntityFrameworkCore;
using FitnessSystem.Infrastructure.Entities;
using FitnessSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace FitnessSystem.Infrastructure.Data;

/// <summary>
/// Контекст базы данных для фитнес-системы
/// </summary>
public class FitnessDbContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
{
    public FitnessDbContext(DbContextOptions<FitnessDbContext> options) : base(options)
    {
    }

    // DbSets для всех сущностей
    public DbSet<Trainer> Trainers { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<TrainingType> TrainingTypes { get; set; }
    public DbSet<TrainingSession> TrainingSessions { get; set; }
    public DbSet<Enrollment> Enrollments { get; set; }
    public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }
    public DbSet<TrainingRoom> TrainingRooms { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(200);
        });

        // Настройка сущности Trainer
        modelBuilder.Entity<Trainer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Specialization).IsRequired().HasMaxLength(200);
            
            // Связь один-к-одному с User
            entity.HasOne(e => e.User)
                .WithOne(u => u.Trainer)
                .HasForeignKey<Trainer>(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Настройка сущности Client
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Phone).IsRequired().HasMaxLength(20);
            
            // Связь один-к-одному с User
            entity.HasOne(e => e.User)
                .WithOne(u => u.Client)
                .HasForeignKey<Client>(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Настройка сущности TrainingType
        modelBuilder.Entity<TrainingType>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
        });

        // Настройка сущности TrainingSession
        modelBuilder.Entity<TrainingSession>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Date).IsRequired();
            entity.Property(e => e.Time).IsRequired();
            entity.Property(e => e.Duration).IsRequired();
            entity.Property(e => e.IsGroup).IsRequired();
            entity.Property(e => e.MaxParticipants).IsRequired();
            
            // Связь многие-к-одному с TrainingType
            entity.HasOne(e => e.TrainingType)
                .WithMany(tt => tt.TrainingSessions)
                .HasForeignKey(e => e.TrainingTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // Связь многие-к-одному с Trainer
            entity.HasOne(e => e.Trainer)
                .WithMany(t => t.TrainingSessions)
                .HasForeignKey(e => e.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // Связь многие-к-одному с TrainingRoom (зал)
            entity.HasOne(e => e.TrainingRoom)
                .WithMany(tr => tr.TrainingSessions)
                .HasForeignKey(e => e.TrainingRoomId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Настройка сущности Enrollment (связь многие-ко-многим)
        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            // Связь многие-к-одному с Client
            entity.HasOne(e => e.Client)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.ClientId)
                .OnDelete(DeleteBehavior.Cascade);
            
            // Связь многие-к-одному с TrainingSession
            entity.HasOne(e => e.TrainingSession)
                .WithMany(ts => ts.Enrollments)
                .HasForeignKey(e => e.TrainingSessionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Уникальный индекс для предотвращения дублирования записей
            entity.HasIndex(e => new { e.ClientId, e.TrainingSessionId })
                .IsUnique();
        });

        // Настройка сущности SubscriptionPlan
        modelBuilder.Entity<SubscriptionPlan>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.IncludedVisits).IsRequired();
            entity.Property(e => e.DurationDays).IsRequired();
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
        });

        // Настройка сущности Subscription
        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.Client)
                .WithMany(c => c.Subscriptions)
                .HasForeignKey(e => e.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Plan)
                .WithMany(p => p.Subscriptions)
                .HasForeignKey(e => e.SubscriptionPlanId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}

