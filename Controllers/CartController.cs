using Microsoft.AspNetCore.Mvc;
using ResinArt.Models;
using ResinArt.Repositories;
using ResinArt.Services;
using ResinArt.ViewModels;

namespace ResinArt.Controllers;

public class CartController : Controller
{
    private readonly ICartService _cart;
    private readonly IProductRepository _products;
    private readonly ISettingsService _settings;

    public CartController(ICartService cart, IProductRepository products, ISettingsService settings)
    {
        _cart = cart;
        _products = products;
        _settings = settings;
    }

    private async Task<CartViewModel> BuildAsync()
    {
        var subtotal = _cart.Subtotal;
        var freeOver = await _settings.GetDecimalAsync(SiteSetting.Keys.FreeShippingOver, 3000);
        var shipping = subtotal >= freeOver || subtotal == 0 ? 0 : await _settings.GetDecimalAsync(SiteSetting.Keys.ShippingFee, 60);
        return new CartViewModel
        {
            Lines = _cart.GetLines(),
            Subtotal = subtotal,
            ShippingFee = shipping,
            DepositPercent = await _settings.GetIntAsync(SiteSetting.Keys.DepositPercent, 50)
        };
    }

    public async Task<IActionResult> Index() => View(await BuildAsync());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int? sizeId, string? color, string? engraving,
        bool photoAddOn = false, int quantity = 1, string? returnUrl = null)
    {
        var product = await _products.GetWithDetailsAsync(productId);
        if (product == null || !product.IsPublished) return NotFound();

        var size = product.Sizes.FirstOrDefault(s => s.Id == sizeId) ?? product.Sizes.OrderBy(s => s.SortOrder).FirstOrDefault();
        var price = size?.Price ?? product.BasePrice;
        if (photoAddOn && product.AllowPhotoAddOn) price += product.PhotoAddOnPrice;

        _cart.Add(new CartLine
        {
            ProductId = product.Id,
            ProductName = product.Name,
            ProductNameEn = product.NameEn,
            Slug = product.Slug,
            ImageUrl = product.PrimaryImageUrl,
            SizeId = size?.Id,
            SizeLabel = size?.Label,
            SizeLabelEn = size?.LabelEn,
            ColorName = string.IsNullOrWhiteSpace(color) ? null : color,
            EngravingText = string.IsNullOrWhiteSpace(engraving) ? null : engraving.Trim(),
            PhotoAddOn = photoAddOn && product.AllowPhotoAddOn,
            PhotoAddOnPrice = product.AllowPhotoAddOn ? product.PhotoAddOnPrice : 0,
            UnitPrice = price,
            Quantity = Math.Clamp(quantity, 1, 20)
        });

        TempData["CartMessage"] = product.Name;
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Update(string key, int quantity)
    {
        _cart.UpdateQuantity(key, quantity);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(string key)
    {
        _cart.Remove(key);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Clear()
    {
        _cart.Clear();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Count() => Json(new { count = _cart.Count, subtotal = _cart.Subtotal });
}
