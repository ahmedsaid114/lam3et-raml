using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResinArt.Services;
using ResinArt.ViewModels;

namespace ResinArt.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class SettingsController : Controller
{
    private readonly ISettingsService _settings;

    public SettingsController(ISettingsService settings) => _settings = settings;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var rows = await _settings.GetAllRowsAsync();
        return View(new SettingsPageViewModel { Rows = rows, Values = await _settings.GetAllAsync() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(IFormCollection form)
    {
        var values = new Dictionary<string, string>();
        foreach (var key in form.Keys.Where(k => k.StartsWith("s:")))
        {
            var raw = form[key].ToString();
            // الشيك بوكس بيبعت قيمتين (hidden=false + true لو متعلم)، فبناخد النتيجة النهائية
            values[key[2..]] = raw.Contains("true") ? "true" : raw.Contains("false") ? "false" : raw;
        }

        await _settings.SetManyAsync(values);
        await _settings.SaveAsync();
        TempData["AdminMessage"] = "settings";
        return RedirectToAction(nameof(Index));
    }
}
