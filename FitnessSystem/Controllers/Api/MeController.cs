using System.Security.Claims;
using FitnessSystem.Infrastructure.Data;
using FitnessSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessSystem.Controllers.Api;

[ApiController]
[Route("api/me")]
[Authorize]
public class MeController : ControllerBase
{
    private readonly FitnessDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public MeController(FitnessDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId))
            return Unauthorized();

        var user = await _userManager.Users.FirstAsync(u => u.Id == userId);
        var client = await _db.Clients.AsNoTracking().FirstOrDefaultAsync(c => c.UserId == userId);

        return Ok(new
        {
            user.Id,
            user.FullName,
            user.Email,
            Phone = client?.Phone ?? user.PhoneNumber
        });
    }
}

