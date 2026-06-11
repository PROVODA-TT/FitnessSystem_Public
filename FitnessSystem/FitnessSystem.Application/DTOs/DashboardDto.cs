namespace FitnessSystem.Application.DTOs;

/// <summary>
/// DTO для дашборда администратора
/// </summary>
public class AdminDashboardDto
{
    public int TotalClients { get; set; }
    public int TotalTrainers { get; set; }
    public int TodaySessionsCount { get; set; }
    public decimal TotalRevenue { get; set; }
    public List<PopularTrainingTypeDto> PopularTrainingTypes { get; set; } = new();
}

/// <summary>
/// DTO для популярного типа тренировки
/// </summary>
public class PopularTrainingTypeDto
{
    public int TrainingTypeId { get; set; }
    public string TrainingTypeName { get; set; } = string.Empty;
    public int EnrollmentsCount { get; set; }
}

/// <summary>
/// DTO для дашборда клиента
/// </summary>
public class ClientDashboardDto
{
    public SubscriptionInfoDto? ActiveSubscription { get; set; }
    public List<UpcomingSessionDto> UpcomingSessions { get; set; } = new();
    public bool SubscriptionExpiringSoon { get; set; }
    public int DaysUntilExpiration { get; set; }
}

/// <summary>
/// Информация об активном абонементе
/// </summary>
public class SubscriptionInfoDto
{
    public int Id { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalVisits { get; set; }
    public int RemainingVisits { get; set; }
    public int UsedVisits => TotalVisits - RemainingVisits;
    public double UsagePercent => TotalVisits > 0 ? (double)(TotalVisits - RemainingVisits) / TotalVisits * 100 : 0;
    public string StatusColor => GetStatusColor();
    public string StatusText => GetStatusText();

    private string GetStatusColor()
    {
        var daysLeft = (EndDate - DateTime.Today).Days;
        
        if (RemainingVisits == 0 || daysLeft < 0)
            return "danger"; // красный — истёк или нет посещений
        
        if (RemainingVisits <= 3 || daysLeft <= 3)
            return "warning"; // жёлтый — мало осталось
        
        return "success"; // зелёный — всё хорошо
    }

    private string GetStatusText()
    {
        var daysLeft = (EndDate - DateTime.Today).Days;
        
        if (RemainingVisits == 0)
            return "Посещения закончились";
        
        if (daysLeft < 0)
            return "Истёк срок действия";
        
        if (RemainingVisits <= 3 || daysLeft <= 3)
            return "Заканчивается";
        
        return "Активен";
    }
}

/// <summary>
/// DTO для предстоящей тренировки
/// </summary>
public class UpcomingSessionDto
{
    public int TrainingSessionId { get; set; }
    public string TrainingTypeName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public TimeSpan Time { get; set; }
    public string TrainerName { get; set; } = string.Empty;
}

/// <summary>
/// DTO для дашборда тренера
/// </summary>
public class TrainerDashboardDto
{
    public List<TodaySessionDto> TodaySessions { get; set; } = new();
    public int TotalUpcomingClients { get; set; }
}

/// <summary>
/// DTO для занятия сегодня
/// </summary>
public class TodaySessionDto
{
    public int TrainingSessionId { get; set; }
    public string TrainingTypeName { get; set; } = string.Empty;
    public TimeSpan Time { get; set; }
    public int Duration { get; set; }
    public bool IsGroup { get; set; }
    public int EnrolledClients { get; set; }
    public int MaxParticipants { get; set; }
}
