using Microsoft.AspNetCore.Mvc;
using ResinArt.Data;
using ResinArt.Models;
using ResinArt.Services;
using ResinArt.ViewModels;

namespace ResinArt.Controllers;

public class ContactController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ISettingsService _settings;

    public ContactController(ApplicationDbContext context, ISettingsService settings)
    {
        _context = context;
        _settings = settings;
    }

    private async Task LoadInfoAsync()
    {
        ViewData["WhatsApp"] = await _settings.GetAsync(SiteSetting.Keys.WhatsAppNumber, "201000000000");
        ViewData["Phone"] = await _settings.GetAsync(SiteSetting.Keys.ContactPhone);
        ViewData["Email"] = await _settings.GetAsync(SiteSetting.Keys.ContactEmail);
        ViewData["Address"] = await _settings.GetAsync(SiteSetting.Keys.ContactAddress);
        ViewData["Hours"] = await _settings.GetAsync(SiteSetting.Keys.WorkingHours);
    }

    public async Task<IActionResult> Index()
    {
        await LoadInfoAsync();
        return View(new ContactViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ContactViewModel model)
    {
        await LoadInfoAsync();
        if (!ModelState.IsValid) return View(model);

        _context.ContactMessages.Add(new ContactMessage
        {
            Name = model.Name.Trim(),
            Phone = model.Phone.Trim(),
            Email = model.Email?.Trim(),
            Subject = model.Subject?.Trim(),
            Body = model.Body.Trim()
        });
        await _context.SaveChangesAsync();
        TempData["ContactSent"] = "1";
        return RedirectToAction(nameof(Index));
    }
}
