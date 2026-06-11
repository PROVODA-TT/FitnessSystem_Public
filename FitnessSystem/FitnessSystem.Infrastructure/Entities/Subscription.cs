namespace FitnessSystem.Infrastructure.Entities;

/// <summary>
/// Абонемент конкретного клиента
/// </summary>
public class Subscription
{
    public int Id { get; set; }

    public int ClientId { get; set; }
    public int SubscriptionPlanId { get; set; }

    /// <summary>
    /// Дата начала действия абонемента
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// Дата окончания действия абонемента
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// Сколько посещений ещё осталось
    /// </summary>
    public int RemainingVisits { get; set; }

    /// <summary>
    /// Является ли абонемент активным (не истёк и не заблокирован)
    /// </summary>
    public bool IsActive { get; set; } = true;

    // Навигационные свойства
    public Client Client { get; set; } = null!;
    public SubscriptionPlan Plan { get; set; } = null!;
}

