using Microsoft.AspNetCore.Mvc;
using ResinArt.Models;
using ResinArt.Repositories;
using ResinArt.Services;
using ResinArt.ViewModels;

namespace ResinArt.Controllers;

public class ProductController : Controller
{
    private readonly IProductRepository _products;
    private readonly ISettingsService _settings;

    public ProductController(IProductRepository products, ISettingsService settings)
    {
        _products = products;
        _settings = settings;
    }

    [HttpGet("/product/{slug}")]
    public async Task<IActionResult> Details(string slug)
    {
        var product = await _products.GetPublishedBySlugAsync(slug);
        if (product == null) return NotFound();

        var model = new ProductViewModel
        {
            Product = product,
            Related = await _products.GetRelatedAsync(product, 4),
            DepositPercent = await _settings.GetIntAsync(SiteSetting.Keys.DepositPercent, 50),
            WhatsAppNumber = await _settings.GetAsync(SiteSetting.Keys.WhatsAppNumber, "201000000000")
        };
        return View(model);
    }
}
