namespace FitnessSystem.Application.DTOs;

/// <summary>
/// DTO для тренировочного занятия
/// </summary>
public class TrainingSessionDto
{
    public int Id { get; set; }
    public int TrainingTypeId { get; set; }
    public string TrainingTypeName { get; set; } = string.Empty;
    public int TrainerId { get; set; }
    public string TrainerName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public TimeSpan Time { get; set; }
    public int Duration { get; set; }
    public bool IsGroup { get; set; }
    public int MaxParticipants { get; set; }
    public int CurrentParticipants { get; set; }
    public int? TrainingRoomId { get; set; }
    public string? TrainingRoomName { get; set; }
}

/// <summary>
/// DTO для создания/обновления тренировочного занятия
/// </summary>
public class CreateTrainingSessionDto
{
    public int TrainingTypeId { get; set; }
    public int TrainerId { get; set; }
    public DateTime Date { get; set; }
    public TimeSpan Time { get; set; }
    public int Duration { get; set; }
    public bool IsGroup { get; set; }
    public int MaxParticipants { get; set; }
    public int? TrainingRoomId { get; set; }
}

/// <summary>
/// DTO для события в календаре (FullCalendar)
/// </summary>
public class CalendarEventDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public string Color { get; set; } = string.Empty;
    public bool AllDay { get; set; } = false;
    public CalendarEventExtendedProps ExtendedProps { get; set; } = new();
}

/// <summary>
/// Дополнительные свойства события календаря
/// </summary>
public class CalendarEventExtendedProps
{
    public int TrainingSessionId { get; set; }
    public string TrainingTypeName { get; set; } = string.Empty;
    public string TrainerName { get; set; } = string.Empty;
    public int Duration { get; set; }
    public bool IsGroup { get; set; }
    public int MaxParticipants { get; set; }
    public int CurrentParticipants { get; set; }
    public int AvailableSlots { get; set; }
    public bool IsFullyBooked => CurrentParticipants >= MaxParticipants;
    public int? TrainingRoomId { get; set; }
    public string? TrainingRoomName { get; set; }
}








