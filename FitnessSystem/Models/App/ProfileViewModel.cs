using FitnessSystem.Application.DTOs;

namespace FitnessSystem.Models.App;

public class ProfileViewModel
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    public IEnumerable<EnrollmentDto> Enrollments { get; set; } = Array.Empty<EnrollmentDto>();
}

