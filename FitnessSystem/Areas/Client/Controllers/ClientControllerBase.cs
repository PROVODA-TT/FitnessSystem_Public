using System.Security.Claims;
using FitnessSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Areas.Client.Controllers;

[Area("client")]
[Authorize(Roles = Roles.Client)]
public abstract class ClientControllerBase : Controller
{
    /// <summary>
    /// Получить ID текущего пользователя из claims
    /// </summary>
    protected int GetCurrentUserId()
    {
        return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    }
}
