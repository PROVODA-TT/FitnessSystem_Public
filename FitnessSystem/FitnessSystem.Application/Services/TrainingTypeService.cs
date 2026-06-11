using FitnessSystem.Application.DTOs;
using FitnessSystem.Infrastructure.Repositories;
using FitnessSystem.Application.Services;
using Microsoft.EntityFrameworkCore;

namespace FitnessSystem.Application.Services;

public class TrainingTypeService : ITrainingTypeService
{
    private readonly IUnitOfWork _unitOfWork;

    public TrainingTypeService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<TrainingTypeDto>> GetAllTrainingTypesAsync()
    {
        return await _unitOfWork.TrainingTypes.Query()
            .Select(tt => new TrainingTypeDto
            {
                Id = tt.Id,
                Name = tt.Name,
                Description = tt.Description
            })
            .ToListAsync();
    }

    public async Task<TrainingTypeDto?> GetTrainingTypeByIdAsync(int id)
    {
        var trainingType = await _unitOfWork.TrainingTypes.GetByIdAsync(id);

        if (trainingType == null)
            return null;

        return new TrainingTypeDto
        {
            Id = trainingType.Id,
            Name = trainingType.Name,
            Description = trainingType.Description
        };
    }

    public async Task<TrainingTypeDto> CreateTrainingTypeAsync(CreateTrainingTypeDto dto)
    {
        var trainingType = new Infrastructure.Entities.TrainingType
        {
            Name = dto.Name,
            Description = dto.Description
        };

        await _unitOfWork.TrainingTypes.AddAsync(trainingType);
        await _unitOfWork.SaveChangesAsync();

        return new TrainingTypeDto
        {
            Id = trainingType.Id,
            Name = trainingType.Name,
            Description = trainingType.Description
        };
    }

    public async Task<bool> UpdateTrainingTypeAsync(int id, CreateTrainingTypeDto dto)
    {
        var trainingType = await _unitOfWork.TrainingTypes.GetByIdAsync(id);

        if (trainingType == null)
            return false;

        trainingType.Name = dto.Name;
        trainingType.Description = dto.Description;

        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteTrainingTypeAsync(int id)
    {
        var trainingType = await _unitOfWork.TrainingTypes.GetByIdAsync(id);

        if (trainingType == null)
            return false;

        _unitOfWork.TrainingTypes.Remove(trainingType);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
}
