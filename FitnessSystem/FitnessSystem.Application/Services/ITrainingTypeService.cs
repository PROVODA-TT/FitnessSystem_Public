using FitnessSystem.Application.DTOs;

namespace FitnessSystem.Application.Services;

/// <summary>
/// Интерфейс сервиса для работы с типами тренировок
/// </summary>
public interface ITrainingTypeService
{
    Task<IEnumerable<TrainingTypeDto>> GetAllTrainingTypesAsync();
    Task<TrainingTypeDto?> GetTrainingTypeByIdAsync(int id);
    Task<TrainingTypeDto> CreateTrainingTypeAsync(CreateTrainingTypeDto dto);
    Task<bool> UpdateTrainingTypeAsync(int id, CreateTrainingTypeDto dto);
    Task<bool> DeleteTrainingTypeAsync(int id);
}








