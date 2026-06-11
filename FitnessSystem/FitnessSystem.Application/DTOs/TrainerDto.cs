namespace FitnessSystem.Application.DTOs;

/// <summary>
/// DTO для тренера
/// </summary>
public class TrainerDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
}

/// <summary>
/// DTO для создания/обновления тренера
/// </summary>
public class CreateTrainerDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string? Password { get; set; }
}








