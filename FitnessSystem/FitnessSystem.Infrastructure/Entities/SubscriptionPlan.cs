namespace FitnessSystem.Infrastructure.Entities;

/// <summary>
/// Тариф/план абонемента
/// </summary>
public class SubscriptionPlan
{
    public int Id { get; set; }

    /// <summary>
    /// Название плана (например, \"8 персональных\", \"12 групповых\")
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Описание плана
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Количество посещений, включённых в абонемент
    /// </summary>
    public int IncludedVisits { get; set; }

    /// <summary>
    /// Длительность абонемента в днях с момента активации
    /// </summary>
    public int DurationDays { get; set; }

    /// <summary>
    /// Разрешены ли групповые тренировки по этому плану
    /// </summary>
    public bool AllowGroupTrainings { get; set; }

    /// <summary>
    /// Разрешены ли индивидуальные тренировки по этому плану
    /// </summary>
    public bool AllowIndividualTrainings { get; set; }

    /// <summary>
    /// Цена абонемента (для простоты как decimal, без отдельной валюты)
    /// </summary>
    public decimal Price { get; set; }

    // Навигация
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}

