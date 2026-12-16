using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace ResinArt.Controllers;

/// <summary>تبديل لغة الموقع. بتتحفظ في كوكي عشان تفضل مع الزائر في كل زيارة.</summary>
public class LanguageController : Controller
{
    private static readonly string[] Supported = { "ar", "en" };

    [HttpGet]
    public IActionResult Set(string culture, string? returnUrl = null)
    {
        if (!Supported.Contains(culture)) culture = "ar";
        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1), IsEssential = true, HttpOnly = false });

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl);
        return RedirectToAction("Index", "Home");
    }
}
