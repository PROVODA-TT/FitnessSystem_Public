using System.Security.Claims;
using FitnessSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Areas.Trainer.Controllers;

[Area("trainer")]
[Authorize(Roles = Roles.Trainer)]
public abstract class TrainerControllerBase : Controller
{
    /// <summary>
    /// Получить ID текущего пользователя из claims
    /// </summary>
    protected int GetCurrentUserId()
    {
        return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    }
}

