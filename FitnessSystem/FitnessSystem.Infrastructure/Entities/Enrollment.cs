namespace FitnessSystem.Infrastructure.Entities;

/// <summary>
/// Сущность-связь для записи клиента на тренировку
/// </summary>
public class Enrollment
{
    public int Id { get; set; }
    
    /// <summary>
    /// Связь с клиентом
    /// </summary>
    public int ClientId { get; set; }
    
    /// <summary>
    /// Связь с тренировочным занятием
    /// </summary>
    public int TrainingSessionId { get; set; }

    /// <summary>
    /// Дата записи
    /// </summary>
    public DateTime EnrollmentDate { get; set; }

    // Навигационные свойства
    public Client Client { get; set; } = null!;
    public TrainingSession TrainingSession { get; set; } = null!;
}
