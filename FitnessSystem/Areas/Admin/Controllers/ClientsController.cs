using FitnessSystem.Application.DTOs;
using FitnessSystem.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Areas.Admin.Controllers;

/// <summary>
/// Контроллер для работы с клиентами (админка)
/// </summary>
public class ClientsController : AdminControllerBase
{
    private readonly IClientService _clientService;
    private readonly IEmailService _emailService;

    public ClientsController(IClientService clientService, IEmailService emailService)
    {
        _clientService = clientService;
        _emailService = emailService;
    }

 public async Task<IActionResult> Index()
 {
 var clients = await _clientService.GetAllClientsAsync();
 return View(clients);
 }

 public async Task<IActionResult> Details(int? id)
 {
 if (id == null)
 return NotFound();

 var client = await _clientService.GetClientByIdAsync(id.Value);
 if (client == null)
 return NotFound();

 return View(client);
 }

 public IActionResult Create()
 {
 return View();
 }

 [HttpPost]
 [ValidateAntiForgeryToken]
 public async Task<IActionResult> Create(CreateClientDto dto)
 {
 if (!ModelState.IsValid)
 return View(dto);

 await _clientService.CreateClientAsync(dto);
 return RedirectToAction(nameof(Index));
 }

 public async Task<IActionResult> Edit(int? id)
 {
 if (id == null)
 return NotFound();

 var client = await _clientService.GetClientByIdAsync(id.Value);
 if (client == null)
 return NotFound();

 var dto = new CreateClientDto
 {
 FullName = client.FullName,
 Email = client.Email,
 Phone = client.Phone
 };

 return View(dto);
 }

 [HttpPost]
 [ValidateAntiForgeryToken]
 public async Task<IActionResult> Edit(int id, CreateClientDto dto)
 {
 if (!ModelState.IsValid)
 return View(dto);

 var result = await _clientService.UpdateClientAsync(id, dto);
 if (!result)
 return NotFound();

 return RedirectToAction(nameof(Index));
 }

 public async Task<IActionResult> Delete(int? id)
 {
 if (id == null)
 return NotFound();

 var client = await _clientService.GetClientByIdAsync(id.Value);
 if (client == null)
 return NotFound();

 return View(client);
 }


    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _clientService.DeleteClientAsync(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> SendEmail(int id, string subject, string message)
    {
        var client = await _clientService.GetClientByIdAsync(id);
        if (client == null || string.IsNullOrEmpty(client.Email))
        {
            TempData["Error"] = "Клиент не найден или email не указан";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            await _emailService.SendEmailAsync(client.Email, subject, $"<h3>{subject}</h3><p>{message}</p>");
            TempData["Success"] = $"Письмо отправлено клиенту {client.FullName}";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Ошибка при отправке письма: {ex.Message}";
        }

        return RedirectToAction(nameof(Index));
    }
}

