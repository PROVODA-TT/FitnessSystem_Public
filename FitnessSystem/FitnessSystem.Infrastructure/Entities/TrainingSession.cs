namespace FitnessSystem.Infrastructure.Entities;

/// <summary>
/// Сущность тренировочного занятия
/// </summary>
public class TrainingSession
{
    public int Id { get; set; }
    
    /// <summary>
    /// Связь с типом тренировки
    /// </summary>
    public int TrainingTypeId { get; set; }
    
    /// <summary>
    /// Связь с тренером
    /// </summary>
    public int TrainerId { get; set; }
    
    /// <summary>
    /// Дата проведения тренировки
    /// </summary>
    public DateTime Date { get; set; }
    
    /// <summary>
    /// Время начала тренировки
    /// </summary>
    public TimeSpan Time { get; set; }
    
    /// <summary>
    /// Продолжительность тренировки в минутах
    /// </summary>
    public int Duration { get; set; }
    
    /// <summary>
    /// Является ли тренировка групповой
    /// </summary>
    public bool IsGroup { get; set; }
    
    /// <summary>
    /// Максимальное количество участников
    /// </summary>
    public int MaxParticipants { get; set; }
    
    /// <summary>
    /// ID зала, в котором проходит тренировка
    /// </summary>
    public int? TrainingRoomId { get; set; }
    
    // Навигационные свойства
    public TrainingType TrainingType { get; set; } = null!;
    public Trainer Trainer { get; set; } = null!;
    public TrainingRoom? TrainingRoom { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
