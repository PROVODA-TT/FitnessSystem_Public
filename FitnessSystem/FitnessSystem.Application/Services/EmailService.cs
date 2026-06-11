 using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FitnessSystem.Application.Services;

/// <summary>
/// Настройки SMTP сервера
/// </summary>
public class SmtpSettings
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = "Fitness System";
    public bool EnableSsl { get; set; } = true;
}

/// <summary>
/// Модель отправленного письма (для просмотра в админке)
/// </summary>
public class SentEmail
{
    public string Id { get; set; } = string.Empty;
    public string ToEmail { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
    public bool IsDelivered { get; set; }
}

/// <summary>
/// Сервис для отправки email уведомлений.
/// Если SMTP не настроен — сохраняет письма в HTML-файлы для просмотра.
/// </summary>
public class EmailService : IEmailService
{
    private readonly SmtpSettings _smtpSettings;
    private readonly ILogger<EmailService> _logger;
    private readonly string _emailsFolder;

    public EmailService(IOptions<SmtpSettings> smtpSettings, ILogger<EmailService> logger)
    {
        _smtpSettings = smtpSettings.Value;
        _logger = logger;
        _emailsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "sent-emails");

        if (!Directory.Exists(_emailsFolder))
        {
            Directory.CreateDirectory(_emailsFolder);
        }
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        // Если SMTP настроен — отправляем реальное письмо
        if (!string.IsNullOrWhiteSpace(_smtpSettings.Host))
        {
            await SendViaSmtpAsync(toEmail, subject, body);
        }
        else
        {
            // Иначе сохраняем в файл для просмотра
            await SaveToFileAsync(toEmail, subject, body);
        }
    }

    private async Task SendViaSmtpAsync(string toEmail, string subject, string body)
    {
        try
        {
            using var message = new MailMessage
            {
                From = new MailAddress(_smtpSettings.FromEmail, _smtpSettings.FromName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            message.To.Add(toEmail);

            using var client = new SmtpClient(_smtpSettings.Host, _smtpSettings.Port)
            {
                Credentials = new NetworkCredential(_smtpSettings.Username, _smtpSettings.Password),
                EnableSsl = _smtpSettings.EnableSsl
            };

            await client.SendMailAsync(message);
            _logger.LogInformation("Email отправлен: {ToEmail}, Тема: {Subject}", toEmail, subject);

            // Сохраняем копию для просмотра
            await SaveToFileAsync(toEmail, subject, body, delivered: true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при отправке email: {ToEmail}, Тема: {Subject}", toEmail, subject);
            await SaveToFileAsync(toEmail, subject, body, delivered: false, error: ex.Message);
        }
    }

    private async Task SaveToFileAsync(string toEmail, string subject, string body, bool delivered = false, string? error = null)
    {
        var id = Guid.NewGuid().ToString("N")[..8];
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var fileName = $"{timestamp}_{id}.html";
        var filePath = Path.Combine(_emailsFolder, fileName);

        var statusBadge = delivered
            ? "<span style='background:#28a745;color:white;padding:4px 8px;border-radius:4px;'>Отправлено</span>"
            : "<span style='background:#ffc107;color:#333;padding:4px 8px;border-radius:4px;'>Сохранено (SMTP не настроен)</span>";

        var errorBlock = !string.IsNullOrEmpty(error)
            ? $"<div style='background:#f8d7da;color:#721c24;padding:10px;border-radius:5px;margin-bottom:20px;'><strong>Ошибка:</strong> {error}</div>"
            : "";

        var html = $@"<!DOCTYPE html>
<html lang='ru'>
<head>
    <meta charset='UTF-8'>
    <title>{subject}</title>
    <style>
        body {{ margin:0; font-family: Arial, sans-serif; }}
        .meta {{ background:#f8f9fa; padding:15px 20px; border-bottom:1px solid #dee2e6; }}
        .meta-row {{ margin:4px 0; font-size:14px; color:#495057; }}
        .meta-label {{ font-weight:bold; color:#212529; display:inline-block; width:100px; }}
        .content {{ padding:20px; }}
    </style>
</head>
<body>
    <div class='meta'>
        <div class='meta-row'><span class='meta-label'>Кому:</span> {toEmail}</div>
        <div class='meta-row'><span class='meta-label'>Тема:</span> {subject}</div>
        <div class='meta-row'><span class='meta-label'>Дата:</span> {DateTime.Now:dd.MM.yyyy HH:mm:ss}</div>
        <div class='meta-row'><span class='meta-label'>Статус:</span> {statusBadge}</div>
        {errorBlock}
    </div>
    <div class='content'>
        {body}
    </div>
</body>
</html>";

        await File.WriteAllTextAsync(filePath, html);
        _logger.LogInformation("Email сохранён в файл: {FileName}", fileName);
    }

    /// <summary>
    /// Получить список отправленных писем
    /// </summary>
    public List<SentEmail> GetSentEmails()
    {
        if (!Directory.Exists(_emailsFolder))
            return new List<SentEmail>();

        var files = Directory.GetFiles(_emailsFolder, "*.html")
            .OrderByDescending(f => f)
            .Take(100);

        var emails = new List<SentEmail>();

        foreach (var file in files)
        {
            try
            {
                var content = File.ReadAllText(file);
                var fileName = Path.GetFileName(file);

                // Парсим мета-информацию из HTML
                var toMatch = System.Text.RegularExpressions.Regex.Match(content, @"Кому:</span>\s*([^<]+)");
                var subjectMatch = System.Text.RegularExpressions.Regex.Match(content, @"Тема:</span>\s*([^<]+)");
                var dateMatch = System.Text.RegularExpressions.Regex.Match(content, @"Дата:</span>\s*([^<]+)");
                var isDelivered = content.Contains("Отправлено");

                if (DateTime.TryParseExact(dateMatch.Groups[1].Value.Trim(), "dd.MM.yyyy HH:mm:ss",
                    System.Globalization.CultureInfo.InvariantCulture, DateTimeStyles.None, out var sentAt))
                {
                    emails.Add(new SentEmail
                    {
                        Id = fileName.Replace(".html", ""),
                        ToEmail = toMatch.Groups[1].Value.Trim(),
                        Subject = subjectMatch.Groups[1].Value.Trim(),
                        SentAt = sentAt,
                        IsDelivered = isDelivered
                    });
                }
            }
            catch { /* игнорируем повреждённые файлы */ }
        }

        return emails;
    }

    /// <summary>
    /// Получить содержимое письма по ID
    /// </summary>
    public string? GetEmailContent(string id)
    {
        var filePath = Path.Combine(_emailsFolder, $"{id}.html");
        if (File.Exists(filePath))
            return File.ReadAllText(filePath);
        return null;
    }

    public async Task SendWelcomeEmailAsync(string toEmail, string clientName)
    {
        const string subject = "Добро пожаловать в Fitness System!";
        var body = $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: #007bff; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ background: #f9f9f9; padding: 30px; border-radius: 0 0 5px 5px; }}
        .button {{ display: inline-block; padding: 12px 24px; background: #007bff; color: white; text-decoration: none; border-radius: 5px; margin-top: 20px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🏋️ Fitness System</h1>
        </div>
        <div class='content'>
            <h2>Здравствуйте, {clientName}!</h2>
            <p>Добро пожаловать в нашу фитнес-систему! Мы рады приветствовать вас среди наших клиентов.</p>
            <p>Теперь вы можете:</p>
            <ul>
                <li>Записываться на тренировки</li>
                <li>Просматривать расписание занятий</li>
                <li>Отслеживать свои абонементы</li>
                <li>Получать уведомления о предстоящих тренировках</li>
            </ul>
            <p>Желаем вам успехов в достижении фитнес-целей!</p>
            <p style='margin-top: 30px;'>С уважением,<br>Команда Fitness System</p>
        </div>
    </div>
</body>
</html>";

        await SendEmailAsync(toEmail, subject, body);
    }

    public async Task SendSubscriptionActivatedEmailAsync(string toEmail, string clientName, string planName, DateTime endDate, int visitsCount)
    {
        const string subject = "Ваш абонемент активирован!";
        var body = $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: #28a745; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ background: #f9f9f9; padding: 30px; border-radius: 0 0 5px 5px; }}
        .info-box {{ background: white; padding: 20px; border-radius: 5px; margin: 20px 0; }}
        .info-row {{ display: flex; justify-content: space-between; padding: 10px 0; border-bottom: 1px solid #eee; }}
        .info-row:last-child {{ border-bottom: none; }}
        .label {{ font-weight: bold; color: #666; }}
        .value {{ color: #333; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>✅ Абонемент активирован</h1>
        </div>
        <div class='content'>
            <h2>Здравствуйте, {clientName}!</h2>
            <p>Ваш абонемент успешно активирован.</p>
            
            <div class='info-box'>
                <div class='info-row'>
                    <span class='label'>План:</span>
                    <span class='value'>{planName}</span>
                </div>
                <div class='info-row'>
                    <span class='label'>Количество посещений:</span>
                    <span class='value'>{visitsCount}</span>
                </div>
                <div class='info-row'>
                    <span class='label'>Действует до:</span>
                    <span class='value'>{endDate:dd.MM.yyyy}</span>
                </div>
            </div>
            
            <p>Не забудьте записаться на тренировки!</p>
            <p style='margin-top: 30px;'>С уважением,<br>Команда Fitness System</p>
        </div>
    </div>
</body>
</html>";

        await SendEmailAsync(toEmail, subject, body);
    }

    public async Task SendTrainingReminderEmailAsync(string toEmail, string clientName, string trainingType, DateTime trainingDate, TimeSpan trainingTime, string trainerName)
    {
        const string subject = "Напоминание о предстоящей тренировке";
        var body = $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: #17a2b8; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ background: #f9f9f9; padding: 30px; border-radius: 0 0 5px 5px; }}
        .training-info {{ background: white; padding: 20px; border-radius: 5px; margin: 20px 0; border-left: 4px solid #17a2b8; }}
        .info-row {{ display: flex; justify-content: space-between; padding: 10px 0; }}
        .label {{ font-weight: bold; color: #666; }}
        .value {{ color: #333; }}
        .reminder {{ background: #fff3cd; padding: 15px; border-radius: 5px; margin-top: 20px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>⏰ Напоминание о тренировке</h1>
        </div>
        <div class='content'>
            <h2>Здравствуйте, {clientName}!</h2>
            <p>Напоминаем вам о предстоящей тренировке:</p>
            
            <div class='training-info'>
                <div class='info-row'>
                    <span class='label'>Тип тренировки:</span>
                    <span class='value'><strong>{trainingType}</strong></span>
                </div>
                <div class='info-row'>
                    <span class='label'>Дата:</span>
                    <span class='value'>{trainingDate:dd.MM.yyyy} ({GetDayOfWeek(trainingDate)})</span>
                </div>
                <div class='info-row'>
                    <span class='label'>Время:</span>
                    <span class='value'>{trainingTime:hh\\:mm}</span>
                </div>
                <div class='info-row'>
                    <span class='label'>Тренер:</span>
                    <span class='value'>{trainerName}</span>
                </div>
            </div>
            
            <div class='reminder'>
                <strong>💡 Совет:</strong> Приходите за 10-15 минут до начала тренировки, чтобы успеть переодеться и подготовиться.
            </div>
            
            <p>До встречи на тренировке!</p>
            <p style='margin-top: 30px;'>С уважением,<br>Команда Fitness System</p>
        </div>
    </div>
</body>
</html>";

        await SendEmailAsync(toEmail, subject, body);
    }

    public async Task SendSubscriptionExpiringEmailAsync(string toEmail, string clientName, int daysLeft, int visitsLeft)
    {
        const string subject = "Ваш абонемент скоро истекает!";
        var body = $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: #ffc107; color: #333; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ background: #f9f9f9; padding: 30px; border-radius: 0 0 5px 5px; }}
        .warning-box {{ background: #fff3cd; padding: 20px; border-radius: 5px; margin: 20px 0; border-left: 4px solid #ffc107; }}
        .stats {{ display: flex; justify-content: space-around; margin: 20px 0; }}
        .stat-item {{ text-align: center; padding: 15px; background: white; border-radius: 5px; min-width: 120px; }}
        .stat-value {{ font-size: 24px; font-weight: bold; color: #ffc107; }}
        .stat-label {{ font-size: 14px; color: #666; margin-top: 5px; }}
        .cta-button {{ display: inline-block; padding: 12px 24px; background: #ffc107; color: #333; text-decoration: none; border-radius: 5px; margin-top: 20px; font-weight: bold; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>⚠️ Абонемент истекает</h1>
        </div>
        <div class='content'>
            <h2>Здравствуйте, {clientName}!</h2>
            
            <div class='warning-box'>
                <p><strong>Ваш абонемент скоро истекает!</strong></p>
                <p>Не забудьте использовать оставшиеся посещения до окончания срока действия.</p>
            </div>
            
            <div class='stats'>
                <div class='stat-item'>
                    <div class='stat-value'>{daysLeft}</div>
                    <div class='stat-label'>дней осталось</div>
                </div>
                <div class='stat-item'>
                    <div class='stat-value'>{visitsLeft}</div>
                    <div class='stat-label'>посещений осталось</div>
                </div>
            </div>
            
            <p>Посетите наш сайт, чтобы записаться на тренировки или приобрести новый абонемент.</p>
            
            <p style='margin-top: 30px;'>С уважением,<br>Команда Fitness System</p>
        </div>
    </div>
</body>
</html>";

        await SendEmailAsync(toEmail, subject, body);
    }

    private static string GetDayOfWeek(DateTime date)
    {
        return date.DayOfWeek switch
        {
            DayOfWeek.Monday => "Понедельник",
            DayOfWeek.Tuesday => "Вторник",
            DayOfWeek.Wednesday => "Среда",
            DayOfWeek.Thursday => "Четверг",
            DayOfWeek.Friday => "Пятница",
            DayOfWeek.Saturday => "Суббота",
            DayOfWeek.Sunday => "Воскресенье",
            _ => string.Empty
        };
    }
}
