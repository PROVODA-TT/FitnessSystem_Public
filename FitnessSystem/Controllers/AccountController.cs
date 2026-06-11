using System.Security.Claims;
using FitnessSystem.Infrastructure.Data;
using FitnessSystem.Infrastructure.Entities;
using FitnessSystem.Infrastructure.Identity;
using FitnessSystem.Models.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessSystem.Controllers;

public class AccountController : Controller
{
    private readonly FitnessDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountController(
        FitnessDbContext db,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _db = db;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [AllowAnonymous]
    [HttpGet("account/login")]
    public IActionResult Login(string? returnUrl = null)
    {
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost("account/login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await FindByIdentifierAsync(model.Identifier);
        if (user == null)
        {
            ModelState.AddModelError("", "Неверный логин или пароль.");
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(
            user,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: false);

        if (!result.Succeeded)
        {
            ModelState.AddModelError("", "Неверный логин или пароль.");
            return View(model);
        }

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return Redirect(model.ReturnUrl);

        if (await _userManager.IsInRoleAsync(user, Roles.Admin))
            return RedirectToAction("Index", "TrainingSessions", new { area = "admin" });

        if (await _userManager.IsInRoleAsync(user, Roles.Client))
            return RedirectToAction("Index", "Home", new { area = "client" });

        if (await _userManager.IsInRoleAsync(user, Roles.Trainer))
            return RedirectToAction("Index", "Home", new { area = "trainer" });

        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    [HttpGet("account/register")]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [AllowAnonymous]
    [HttpPost("account/register")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = new ApplicationUser
        {
            FullName = model.FullName,
            Email = model.Email,
            UserName = string.IsNullOrWhiteSpace(model.Email) ? model.Phone : model.Email,
            PhoneNumber = model.Phone
        };

        var create = await _userManager.CreateAsync(user, model.Password);
        if (!create.Succeeded)
        {
            foreach (var err in create.Errors)
                ModelState.AddModelError("", err.Description);
            return View(model);
        }

        await _userManager.AddToRoleAsync(user, Roles.Client);

        var client = await _db.Clients.FirstOrDefaultAsync(c => c.UserId == user.Id);
        if (client == null)
        {
            _db.Clients.Add(new Client { UserId = user.Id, Phone = model.Phone });
            await _db.SaveChangesAsync();
        }

        await _signInManager.SignInAsync(user, isPersistent: true);
        return RedirectToAction("Index", "Home", new { area = "client" });
    }

    [Authorize]
    [HttpPost("account/logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }


    [AllowAnonymous]
    [HttpGet("account/denied")]
    public IActionResult Denied()
    {
        return View();
    }

    private Task<ApplicationUser?> FindByIdentifierAsync(string identifier)
    {
        identifier = identifier.Trim();
        if (identifier.Contains('@'))
            return _userManager.FindByEmailAsync(identifier);

        return _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == identifier || u.UserName == identifier);
    }
}

