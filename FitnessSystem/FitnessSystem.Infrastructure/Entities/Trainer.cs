namespace FitnessSystem.Infrastructure.Entities;

using FitnessSystem.Infrastructure.Identity;

/// <summary>
/// Сущность тренера
/// </summary>
public class Trainer
{
    public int Id { get; set; }
    
    /// <summary>
    /// Связь с пользователем
    /// </summary>
    public int UserId { get; set; }
    
    /// <summary>
    /// Специализация тренера
    /// </summary>
    public string Specialization { get; set; } = string.Empty;
    
    // Навигационные свойства
    public ApplicationUser User { get; set; } = null!;
    public ICollection<TrainingSession> TrainingSessions { get; set; } = new List<TrainingSession>();
}
