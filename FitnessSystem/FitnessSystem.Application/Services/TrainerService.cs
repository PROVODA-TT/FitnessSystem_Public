using FitnessSystem.Application.DTOs;
using FitnessSystem.Infrastructure.Repositories;
using FitnessSystem.Application.Services;
using FitnessSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FitnessSystem.Application.Services;

public class TrainerService : ITrainerService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager;

    public TrainerService(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
    {
        _unitOfWork = unitOfWork;
        _userManager = userManager;
    }

    public async Task<IEnumerable<TrainerDto>> GetAllTrainersAsync()
    {
        return await _unitOfWork.Trainers.Query()
            .Include(t => t.User)
            .Select(t => new TrainerDto
            {
                Id = t.Id,
                UserId = t.UserId,
                FullName = t.User.FullName,
                Email = t.User.Email ?? string.Empty,
                Specialization = t.Specialization
            })
            .ToListAsync();
    }

    public async Task<TrainerDto?> GetTrainerByIdAsync(int id)
    {
        var trainer = await _unitOfWork.Trainers.Query()
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (trainer == null)
            return null;

        return new TrainerDto
        {
            Id = trainer.Id,
            UserId = trainer.UserId,
            FullName = trainer.User.FullName,
            Email = trainer.User.Email ?? string.Empty,
            Specialization = trainer.Specialization
        };
    }

    public async Task<int> GetTotalTrainersCountAsync()
    {
        return await _unitOfWork.Trainers.Query().CountAsync();
    }

    public async Task<TrainerDto?> GetTrainerByUserIdAsync(int userId)
    {
        var trainer = await _unitOfWork.Trainers.Query()
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.UserId == userId);

        if (trainer == null)
            return null;

        return new TrainerDto
        {
            Id = trainer.Id,
            UserId = trainer.UserId,
            FullName = trainer.User.FullName,
            Email = trainer.User.Email ?? string.Empty,
            Specialization = trainer.Specialization
        };
    }

    public async Task<TrainerDto> CreateTrainerAsync(CreateTrainerDto dto)
    {
        var user = new ApplicationUser
        {
            FullName = dto.FullName,
            Email = dto.Email,
            UserName = dto.Email
        };

        var password = string.IsNullOrWhiteSpace(dto.Password) ? "ChangeMe123!" : dto.Password;

        var createResult = await _userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
        {
            var details = string.Join("; ", createResult.Errors.Select(e => $"{e.Code}: {e.Description}"));
            throw new InvalidOperationException($"Failed to create user. {details}");
        }

        await _userManager.AddToRoleAsync(user, Roles.Trainer);

        var trainer = new Infrastructure.Entities.Trainer
        {
            UserId = user.Id,
            Specialization = dto.Specialization
        };

        await _unitOfWork.Trainers.AddAsync(trainer);
        await _unitOfWork.SaveChangesAsync();

        return new TrainerDto
        {
            Id = trainer.Id,
            UserId = trainer.UserId,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Specialization = trainer.Specialization
        };
    }

    public async Task<bool> UpdateTrainerAsync(int id, CreateTrainerDto dto)
    {
        var trainer = await _unitOfWork.Trainers.Query()
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (trainer == null)
            return false;

        trainer.User.FullName = dto.FullName;
        trainer.User.Email = dto.Email;
        trainer.User.UserName = dto.Email;
        trainer.Specialization = dto.Specialization;

        var updateResult = await _userManager.UpdateAsync(trainer.User);
        if (!updateResult.Succeeded)
            return false;

        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteTrainerAsync(int id)
    {
        var trainer = await _unitOfWork.Trainers.Query()
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (trainer == null)
            return false;

        var deleteResult = await _userManager.DeleteAsync(trainer.User);
        return deleteResult.Succeeded;
    }
}
