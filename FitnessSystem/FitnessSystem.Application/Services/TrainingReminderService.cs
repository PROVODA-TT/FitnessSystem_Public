using FitnessSystem.Infrastructure.Repositories;
using FitnessSystem.Application.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FitnessSystem.Application.Services;

public class TrainingReminderService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TrainingReminderService> _logger;

    public TrainingReminderService(IServiceProvider serviceProvider, ILogger<TrainingReminderService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Сервис напоминаний о тренировках запущен");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var now = DateTime.Now;
                var nextRun = now.Date.AddHours(now.Hour + 1);
                var delay = nextRun - now;

                if (delay.TotalMilliseconds > 0)
                {
                    await Task.Delay(delay, stoppingToken);
                }

                await SendRemindersAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при отправке напоминаний");
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }

        _logger.LogInformation("Сервис напоминаний о тренировках остановлен");
    }

    private async Task SendRemindersAsync(CancellationToken stoppingToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

        var tomorrow = DateTime.Today.AddDays(1);

        var enrollments = await unitOfWork.Enrollments.Query()
            .Include(e => e.Client)
            .ThenInclude(c => c.User)
            .Include(e => e.TrainingSession)
            .ThenInclude(ts => ts.TrainingType)
            .Include(e => e.TrainingSession)
            .ThenInclude(ts => ts.Trainer)
            .ThenInclude(t => t.User)
            .Where(e => e.TrainingSession.Date == tomorrow)
            .Where(e => !string.IsNullOrEmpty(e.Client.User.Email))
            .ToListAsync(stoppingToken);

        foreach (var enrollment in enrollments)
        {
            if (stoppingToken.IsCancellationRequested)
                break;

            try
            {
                await emailService.SendTrainingReminderEmailAsync(
                    enrollment.Client.User.Email,
                    enrollment.Client.User.FullName,
                    enrollment.TrainingSession.TrainingType.Name,
                    enrollment.TrainingSession.Date,
                    enrollment.TrainingSession.Time,
                    enrollment.TrainingSession.Trainer.User.FullName);

                _logger.LogInformation(
                    "Напоминание отправлено: {Email} о тренировке {TrainingType} {Date}",
                    enrollment.Client.User.Email,
                    enrollment.TrainingSession.TrainingType.Name,
                    enrollment.TrainingSession.Date);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при отправке напоминания: {Email}", enrollment.Client.User.Email);
            }
        }
    }
}
