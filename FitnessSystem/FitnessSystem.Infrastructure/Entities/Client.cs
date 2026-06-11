namespace FitnessSystem.Infrastructure.Entities;

using FitnessSystem.Infrastructure.Identity;

/// <summary>
/// Сущность клиента
/// </summary>
public class Client
{
    public int Id { get; set; }
    
    /// <summary>
    /// Связь с пользователем
    /// </summary>
    public int UserId { get; set; }
    
    /// <summary>
    /// Телефон клиента
    /// </summary>
    public string Phone { get; set; } = string.Empty;
    
    // Навигационные свойства
    public ApplicationUser User { get; set; } = null!;
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
