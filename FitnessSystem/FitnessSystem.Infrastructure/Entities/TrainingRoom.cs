namespace FitnessSystem.Infrastructure.Entities;

/// <summary>
/// Сущность зала для тренировок
/// </summary>
public class TrainingRoom
{
    public int Id { get; set; }
    
    /// <summary>
    /// Название зала
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Описание зала
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Вместимость зала (максимальное количество участников)
    /// </summary>
    public int Capacity { get; set; }
    
    /// <summary>
    /// Зал активен (доступен для расписания)
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    // Навигационные свойства
    public ICollection<TrainingSession> TrainingSessions { get; set; } = new List<TrainingSession>();
}
