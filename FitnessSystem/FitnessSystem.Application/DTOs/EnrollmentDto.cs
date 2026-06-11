namespace FitnessSystem.Application.DTOs;

/// <summary>
/// DTO для записи на тренировку
/// </summary>
public class EnrollmentDto
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string ClientPhone { get; set; } = string.Empty;
    public int TrainingSessionId { get; set; }
    public string TrainingSessionInfo { get; set; } = string.Empty;
    public DateTime TrainingSessionDate { get; set; }
    public DateTime EnrollmentDate { get; set; }
}

/// <summary>
/// DTO для создания записи на тренировку
/// </summary>
public class CreateEnrollmentDto
{
    public int ClientId { get; set; }
    public int TrainingSessionId { get; set; }
}



