namespace FitnessSystem.Application.DTOs;

/// <summary>
/// DTO для типа тренировки
/// </summary>
public class TrainingTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

/// <summary>
/// DTO для создания/обновления типа тренировки
/// </summary>
public class CreateTrainingTypeDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}








