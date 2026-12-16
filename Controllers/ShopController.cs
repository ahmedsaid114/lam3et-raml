using Microsoft.AspNetCore.Mvc;
using ResinArt.Repositories;
using ResinArt.ViewModels;

namespace ResinArt.Controllers;

public class ShopController : Controller
{
    private readonly IProductRepository _products;
    private readonly ICategoryRepository _categories;

    public ShopController(IProductRepository products, ICategoryRepository categories)
    {
        _products = products;
        _categories = categories;
    }

    public async Task<IActionResult> Index(string? category, string? search, string? sort)
    {
        var categories = await _categories.GetActiveWithProductsAsync();
        var current = string.IsNullOrWhiteSpace(category) ? null : categories.FirstOrDefault(c => c.Slug == category);
        var products = await _products.GetPublishedWithDetailsAsync(current?.Id, search, sort);
        var model = new ShopViewModel
        {
            Products = products,
            Categories = categories,
            CurrentCategory = current,
            Search = search,
            Sort = sort ?? "featured"
        };
        return View(model);
    }
}
