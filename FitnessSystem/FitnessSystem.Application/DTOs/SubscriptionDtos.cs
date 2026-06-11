namespace FitnessSystem.Application.DTOs;

public class SubscriptionPlanDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int IncludedVisits { get; set; }
    public int DurationDays { get; set; }
    public bool AllowGroupTrainings { get; set; }
    public bool AllowIndividualTrainings { get; set; }
    public decimal Price { get; set; }
}

public class CreateSubscriptionPlanDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int IncludedVisits { get; set; }
    public int DurationDays { get; set; }
    public bool AllowGroupTrainings { get; set; } = true;
    public bool AllowIndividualTrainings { get; set; } = true;
    public decimal Price { get; set; }
}

public class SubscriptionDto
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public int SubscriptionPlanId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int RemainingVisits { get; set; }
    public bool IsActive { get; set; }
    public string StatusColor => GetStatusColor();
    public string StatusText => GetStatusText();

    private string GetStatusColor()
    {
        var daysLeft = (EndDate - DateTime.Today).Days;
        
        if (!IsActive || RemainingVisits == 0 || daysLeft < 0)
            return "secondary"; // серый — неактивен
        
        if (RemainingVisits <= 3 || daysLeft <= 3)
            return "warning"; // жёлтый — мало осталось
        
        return "success"; // зелёный — всё хорошо
    }

    private string GetStatusText()
    {
        var daysLeft = (EndDate - DateTime.Today).Days;
        
        if (!IsActive)
            return "Неактивен";
        
        if (RemainingVisits == 0)
            return "Посещения закончились";
        
        if (daysLeft < 0)
            return "Истёк";
        
        if (RemainingVisits <= 3 || daysLeft <= 3)
            return "Заканчивается";
        
        return "Активен";
    }
}

public class CreateSubscriptionDto
{
    public int ClientId { get; set; }
    public int SubscriptionPlanId { get; set; }
    public DateTime StartDate { get; set; }
}

