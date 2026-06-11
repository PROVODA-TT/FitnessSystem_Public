using FitnessSystem.Infrastructure.Entities;
using Microsoft.AspNetCore.Identity;

namespace FitnessSystem.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<int>
{
    public string FullName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Client? Client { get; set; }
    public Trainer? Trainer { get; set; }
}

