namespace FitnessSystem.Models.Trainer;

public class TrainerScheduleItemViewModel
{
    public int TrainingSessionId { get; set; }
    public string TrainingTypeName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public TimeSpan Time { get; set; }
    public int Duration { get; set; }
    public bool IsGroup { get; set; }
    public int MaxParticipants { get; set; }
    public int CurrentParticipants { get; set; }
}

