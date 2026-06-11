namespace FitnessSystem.Infrastructure.Entities;

/// <summary>
/// Сущность типа тренировки
/// </summary>
public class TrainingType
{
    public int Id { get; set; }
    
    /// <summary>
    /// Название типа тренировки
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Описание типа тренировки
    /// </summary>
    public string Description { get; set; } = string.Empty;
    
    // Навигационные свойства
    public ICollection<TrainingSession> TrainingSessions { get; set; } = new List<TrainingSession>();
}
