namespace FitnessSystem.Models.Trainer;

public class TrainerSessionFormViewModel
{
    public int? Id { get; set; }
    public int TrainingTypeId { get; set; }
    public DateTime Date { get; set; }
    public TimeSpan Time { get; set; }
    public int Duration { get; set; }
    public bool IsGroup { get; set; }
    public int MaxParticipants { get; set; }
    public int? TrainingRoomId { get; set; }
}

