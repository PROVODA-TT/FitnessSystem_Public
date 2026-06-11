using FitnessSystem.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Areas.Admin.Controllers;

/// <summary>
/// Контроллер для просмотра отправленных email в админке
/// </summary>
public class EmailLogController : AdminControllerBase
{
    private readonly IEmailService _emailService;

    public EmailLogController(IEmailService emailService)
    {
        _emailService = emailService;
    }

    public IActionResult Index()
    {
        var emails = _emailService.GetSentEmails();
        return View(emails);
    }

    public IActionResult ViewEmail(string id)
    {
        var content = _emailService.GetEmailContent(id);
        if (content == null)
            return NotFound();

        return Content(content, "text/html");
    }
}
