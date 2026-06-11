using FitnessSystem.Application.DTOs;

namespace FitnessSystem.Models.Trainer;

public class TrainerClientDetailsViewModel
{
    public TrainerClientViewModel Client { get; set; } = new();
    public IEnumerable<EnrollmentDto> EnrollmentsWithTrainer { get; set; } = Array.Empty<EnrollmentDto>();
}

