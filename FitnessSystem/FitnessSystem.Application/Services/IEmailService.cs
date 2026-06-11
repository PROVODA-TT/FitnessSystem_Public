 namespace FitnessSystem.Application.Services;

/// <summary>
/// Интерфейс сервиса для отправки email уведомлений
/// </summary>
public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string body);
    Task SendWelcomeEmailAsync(string toEmail, string clientName);
    Task SendSubscriptionActivatedEmailAsync(string toEmail, string clientName, string planName, DateTime endDate, int visitsCount);
    Task SendTrainingReminderEmailAsync(string toEmail, string clientName, string trainingType, DateTime trainingDate, TimeSpan trainingTime, string trainerName);
    Task SendSubscriptionExpiringEmailAsync(string toEmail, string clientName, int daysLeft, int visitsLeft);

    /// <summary>
    /// Получить список отправленных писем (для просмотра в админке)
    /// </summary>
    List<SentEmail> GetSentEmails();

    /// <summary>
    /// Получить содержимое письма по ID
    /// </summary>
    string? GetEmailContent(string id);
}
