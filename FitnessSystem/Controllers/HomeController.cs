using System.Diagnostics;
using FitnessSystem.Models;
using FitnessSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;

        public HomeController(SignInManager<ApplicationUser> signInManager)
        {
            _signInManager = signInManager;
        }

        public IActionResult Index()
        {
            // Если пользователь авторизован, перенаправляем в его кабинет
            if (_signInManager.IsSignedIn(User))
            {
                if (User.IsInRole(Roles.Admin))
                    return RedirectToAction("Index", "Home", new { area = "admin" });
                if (User.IsInRole(Roles.Trainer))
                    return RedirectToAction("Index", "Home", new { area = "trainer" });
                if (User.IsInRole(Roles.Client))
                    return RedirectToAction("Index", "Home", new { area = "client" });
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
