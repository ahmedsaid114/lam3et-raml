using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResinArt.Data;
using ResinArt.Models;
using ResinArt.Repositories;
using ResinArt.Services;
using ResinArt.ViewModels;

namespace ResinArt.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ProductsController : Controller
{
    private readonly IProductRepository _products;
    private readonly ICategoryRepository _categories;
    private readonly IOrderRepository _orders;
    private readonly IFileUploadService _uploads;
    private readonly ISlugService _slugs;
    private readonly ApplicationDbContext _context;

    public ProductsController(IProductRepository products, ICategoryRepository categories, IOrderRepository orders,
        IFileUploadService uploads, ISlugService slugs, ApplicationDbContext context)
    {
        _products = products;
        _categories = categories;
        _orders = orders;
        _uploads = uploads;
        _slugs = slugs;
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, string? status, int page = 1)
    {
        var all = await _products.GetAllWithDetailsAsync();
        if (!string.IsNullOrWhiteSpace(search))
            all = all.Where(p => p.Name.Contains(search) || p.NameEn.Contains(search) || p.Slug.Contains(search)).ToList();
        if (status == "published") all = all.Where(p => p.IsPublished).ToList();
        if (status == "draft") all = all.Where(p => !p.IsPublished).ToList();

        const int pageSize = 12;
        var total = all.Count;
        var pages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Clamp(page, 1, pages);

        ViewData["Search"] = search;
        ViewData["Status"] = status;
        ViewData["Page"] = page;
        ViewData["Pages"] = pages;
        ViewData["Total"] = total;
        return View(all.Skip((page - 1) * pageSize).Take(pageSize).ToList());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new ProductFormViewModel
        {
            Categories = await _categories.GetAllAsync(),
            IsPublished = true,
            AllowColorChoice = true,
            AllowEngraving = true,
            Sizes = new List<ProductSize> { new() { Label = "60×40 سم", LabelEn = "60×40 cm", IsDefault = true } },
            Colors = new List<ProductColorOption> { new() { Name = "أزرق ملكي", NameEn = "Royal blue", Hex = "#0B3954" } }
        };
        return View("Edit", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            form.Categories = await _categories.GetAllAsync();
            return View("Edit", form);
        }

        var product = new Product();
        await ApplyAsync(product, form);
        await _context.SaveChangesAsync();
        TempData["AdminMessage"] = "saved";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _products.GetWithDetailsAsync(id);
        if (product == null) return NotFound();

        var model = new ProductFormViewModel
        {
            Id = product.Id,
            Name = product.Name,
            NameEn = product.NameEn,
            Slug = product.Slug,
            ShortDescription = product.ShortDescription,
            ShortDescriptionEn = product.ShortDescriptionEn,
            Description = product.Description,
            DescriptionEn = product.DescriptionEn,
            Materials = product.Materials,
            MaterialsEn = product.MaterialsEn,
            CareNote = product.CareNote,
            CareNoteEn = product.CareNoteEn,
            CategoryId = product.CategoryId,
            BasePrice = product.BasePrice,
            IsFeatured = product.IsFeatured,
            IsPublished = product.IsPublished,
            AllowColorChoice = product.AllowColorChoice,
            AllowEngraving = product.AllowEngraving,
            AllowPhotoAddOn = product.AllowPhotoAddOn,
            PhotoAddOnPrice = product.PhotoAddOnPrice,
            EngravingHint = product.EngravingHint,
            EngravingHintEn = product.EngravingHintEn,
            SortOrder = product.SortOrder,
            Categories = await _categories.GetAllAsync(),
            Sizes = product.Sizes.OrderBy(s => s.SortOrder).ToList(),
            Colors = product.ColorOptions.OrderBy(c => c.SortOrder).ToList(),
            Images = product.Images.OrderBy(i => i.SortOrder).ToList()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductFormViewModel form)
    {
        // أوامر الصور (تحريك/حذف) بتيجي مع نفس الفورم
        if (!string.IsNullOrWhiteSpace(form.ImageAction))
        {
            var parts = form.ImageAction.Split(':');
            if (parts.Length == 2 && int.TryParse(parts[1], out var imageId))
            {
                if (parts[0] == "delete")
                {
                    var image = await _context.ProductImages.FirstOrDefaultAsync(i => i.Id == imageId && i.ProductId == id);
                    if (image != null)
                    {
                        _uploads.Delete(image.Url);
                        _context.ProductImages.Remove(image);
                        await _context.SaveChangesAsync();
                    }
                }
                else if (parts[0] is "up" or "down")
                {
                    await MoveImageAsync(id, imageId, parts[0]);
                }
            }
            return RedirectToAction(nameof(Edit), new { id });
        }

        var product = await _products.GetWithDetailsAsync(id);
        if (product == null) return NotFound();

        if (!ModelState.IsValid)
        {
            form.Id = id;
            form.Categories = await _categories.GetAllAsync();
            form.Images = product.Images.OrderBy(i => i.SortOrder).ToList();
            form.Sizes = form.Sizes ?? new List<ProductSize>();
            form.Colors = form.Colors ?? new List<ProductColorOption>();
            return View(form);
        }

        form.Id = id;
        await ApplyAsync(product, form);
        await _context.SaveChangesAsync();
        TempData["AdminMessage"] = "saved";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// بتحفظ بيانات المنتج. بنكتب المقاسات والألوان والصور عن طريق الـ DbContext مباشرة
    /// بمفتاح ProductId صريح، مش عن طريق الـ navigation properties، عشان SQLite ميرفضش
    /// الترتيب اللي بيحصل فيه حذف وإضافة لنفس الجدول في نفس الأمر.
    /// </summary>
    private async Task ApplyAsync(Product product, ProductFormViewModel form)
    {
        product.Name = form.Name.Trim();
        product.NameEn = (form.NameEn ?? "").Trim();
        product.ShortDescription = form.ShortDescription.Trim();
        product.ShortDescriptionEn = (form.ShortDescriptionEn ?? "").Trim();
        product.Description = form.Description;
        product.DescriptionEn = form.DescriptionEn;
        product.Materials = form.Materials;
        product.MaterialsEn = form.MaterialsEn;
        product.CareNote = form.CareNote;
        product.CareNoteEn = form.CareNoteEn;
        product.CategoryId = form.CategoryId;
        product.IsFeatured = form.IsFeatured;
        product.IsPublished = form.IsPublished;
        product.AllowColorChoice = form.AllowColorChoice;
        product.AllowEngraving = form.AllowEngraving;
        product.AllowPhotoAddOn = form.AllowPhotoAddOn;
        product.PhotoAddOnPrice = form.AllowPhotoAddOn ? form.PhotoAddOnPrice : 0;
        product.EngravingHint = form.EngravingHint;
        product.EngravingHintEn = form.EngravingHintEn;
        product.SortOrder = form.SortOrder;
        product.UpdatedAt = DateTime.UtcNow;

        var baseSlug = string.IsNullOrWhiteSpace(form.Slug)
            ? _slugs.Slugify(string.IsNullOrWhiteSpace(form.NameEn) ? form.Name : form.NameEn!)
            : _slugs.Slugify(form.Slug!);
        product.Slug = _slugs.EnsureUnique(baseSlug, s => _products.SlugExistsAsync(s, form.Id > 0 ? form.Id : null).GetAwaiter().GetResult());

        var sizes = (form.Sizes ?? new List<ProductSize>())
            .Where(s => !string.IsNullOrWhiteSpace(s.Label))
            .Select((s, i) => new { s.Label, s.LabelEn, s.Price, s.IsDefault, Index = i })
            .ToList();

        var colors = (form.Colors ?? new List<ProductColorOption>())
            .Where(c => !string.IsNullOrWhiteSpace(c.Name))
            .Select((c, i) => new { c.Name, c.NameEn, c.Hex, Index = i })
            .ToList();

        product.BasePrice = sizes.Count > 0 ? sizes.Min(s => s.Price) : form.BasePrice;

        // المنتج نفسه الأول، عشان يبقى ليه Id قبل أي صفوف تابعة
        if (product.Id == 0) await _products.AddAsync(product);
        await _context.SaveChangesAsync();

        // مسح المقاسات والألوان القديمة في أمر لوحده
        var oldSizes = await _context.ProductSizes.Where(x => x.ProductId == product.Id).ToListAsync();
        var oldColors = await _context.ProductColorOptions.Where(x => x.ProductId == product.Id).ToListAsync();
        if (oldSizes.Count > 0) _context.ProductSizes.RemoveRange(oldSizes);
        if (oldColors.Count > 0) _context.ProductColorOptions.RemoveRange(oldColors);
        if (oldSizes.Count > 0 || oldColors.Count > 0) await _context.SaveChangesAsync();

        foreach (var size in sizes)
        {
            _context.ProductSizes.Add(new ProductSize
            {
                ProductId = product.Id,
                Label = size.Label.Trim(),
                LabelEn = string.IsNullOrWhiteSpace(size.LabelEn) ? null : size.LabelEn.Trim(),
                Price = size.Price,
                SortOrder = size.Index,
                IsDefault = size.IsDefault
            });
        }

        foreach (var color in colors)
        {
            _context.ProductColorOptions.Add(new ProductColorOption
            {
                ProductId = product.Id,
                Name = color.Name.Trim(),
                NameEn = string.IsNullOrWhiteSpace(color.NameEn) ? null : color.NameEn.Trim(),
                Hex = string.IsNullOrWhiteSpace(color.Hex) ? "#087E8B" : color.Hex.Trim(),
                SortOrder = color.Index
            });
        }

        if (sizes.Count > 0 || colors.Count > 0) await _context.SaveChangesAsync();

        // الصور الجديدة
        if (form.NewImages != null && form.NewImages.Count > 0)
        {
            var order = await _context.ProductImages.CountAsync(i => i.ProductId == product.Id);
            foreach (var file in form.NewImages.Where(f => f != null && f.Length > 0).Take(6))
            {
                var result = await _uploads.SaveImageAsync(file, "products");
                if (result.Success && result.Url != null)
                {
                    _context.ProductImages.Add(new ProductImage
                    {
                        ProductId = product.Id,
                        Url = result.Url,
                        AltText = product.Name,
                        SortOrder = order++
                    });
                }
            }
            await _context.SaveChangesAsync();
        }
    }

    /// <summary>تحريك صورة لفوق أو لتحت — الترتيب اللي المدير بيحدده هو اللي بيظهر في الكارد والديتيلز.</summary>
    private async Task MoveImageAsync(int productId, int imageId, string direction)
    {
        var images = await _context.ProductImages.Where(i => i.ProductId == productId)
            .OrderBy(i => i.SortOrder).ThenBy(i => i.Id).ToListAsync();
        var index = images.FindIndex(i => i.Id == imageId);
        if (index < 0) return;

        var swapWith = direction == "up" ? index - 1 : index + 1;
        if (swapWith < 0 || swapWith >= images.Count) return;

        (images[index], images[swapWith]) = (images[swapWith], images[index]);
        for (var i = 0; i < images.Count; i++) images[i].SortOrder = i;
        await _context.SaveChangesAsync();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteImage(int id, int imageId)
    {
        var image = await _context.ProductImages.FirstOrDefaultAsync(i => i.Id == imageId && i.ProductId == id);
        if (image != null)
        {
            _uploads.Delete(image.Url);
            _context.ProductImages.Remove(image);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Edit), new { id });
    }
}
