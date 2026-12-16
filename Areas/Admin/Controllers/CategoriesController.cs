using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResinArt.Models;
using ResinArt.Repositories;
using ResinArt.Services;

namespace ResinArt.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CategoriesController : Controller
{
    private readonly ICategoryRepository _categories;
    private readonly IFileUploadService _uploads;
    private readonly ISlugService _slugs;

    public CategoriesController(ICategoryRepository categories, IFileUploadService uploads, ISlugService slugs)
    {
        _categories = categories;
        _uploads = uploads;
        _slugs = slugs;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var categories = await _categories.GetActiveWithProductsAsync();
        var all = await _categories.GetAllAsync();
        ViewData["ProductCounts"] = all.ToDictionary(c => c.Id, c => c.Products.Count);
        return View(all.OrderBy(c => c.SortOrder).ToList());
    }

    [HttpGet]
    public IActionResult Create() => View("Edit", new Category { IsActive = true, SortOrder = 99 });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category form, IFormFile? image)
    {
        if (!ModelState.IsValid) return View("Edit", form);
        form.Slug = _slugs.EnsureUnique(_slugs.Slugify(string.IsNullOrWhiteSpace(form.NameEn) ? form.Name : form.NameEn),
            s => _categories.SlugExistsAsync(s).GetAwaiter().GetResult());
        if (image != null)
        {
            var result = await _uploads.SaveImageAsync(image, "categories");
            if (result.Success) form.ImageUrl = result.Url;
        }
        await _categories.AddAsync(form);
        await _categories.SaveChangesAsync();
        TempData["AdminMessage"] = "saved";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _categories.GetByIdAsync(id);
        if (category == null) return NotFound();
        return View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category form, IFormFile? image)
    {
        var category = await _categories.GetByIdAsync(id);
        if (category == null) return NotFound();
        if (!ModelState.IsValid) return View(form);

        category.Name = form.Name;
        category.NameEn = form.NameEn;
        category.ShortDescription = form.ShortDescription;
        category.ShortDescriptionEn = form.ShortDescriptionEn;
        category.Description = form.Description;
        category.DescriptionEn = form.DescriptionEn;
        category.IconKey = form.IconKey;
        category.SortOrder = form.SortOrder;
        category.IsActive = form.IsActive;
        if (image != null)
        {
            var result = await _uploads.SaveImageAsync(image, "categories");
            if (result.Success) category.ImageUrl = result.Url;
        }
        _categories.Update(category);
        await _categories.SaveChangesAsync();
        TempData["AdminMessage"] = "saved";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _categories.GetByIdAsync(id);
        if (category == null) return NotFound();
        if (await _categories.HasProductsAsync(id))
        {
            TempData["AdminError"] = "hasProducts";
            return RedirectToAction(nameof(Index));
        }
        _categories.Remove(category);
        await _categories.SaveChangesAsync();
        TempData["AdminMessage"] = "deleted";
        return RedirectToAction(nameof(Index));
    }
}
