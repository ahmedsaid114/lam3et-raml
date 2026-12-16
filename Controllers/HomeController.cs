using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResinArt.Data;
using ResinArt.Models;
using ResinArt.Repositories;
using ResinArt.Services;
using ResinArt.ViewModels;

namespace ResinArt.Controllers;

public class HomeController : Controller
{
    private readonly IProductRepository _products;
    private readonly ICategoryRepository _categories;
    private readonly ApplicationDbContext _context;
    private readonly ISettingsService _settings;
    private readonly ILogger<HomeController> _logger;

    public HomeController(IProductRepository products, ICategoryRepository categories,
        ApplicationDbContext context, ISettingsService settings, ILogger<HomeController> logger)
    {
        _products = products;
        _categories = categories;
        _context = context;
        _settings = settings;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel
        {
            Slides = await _context.HeroSlides.Where(s => s.IsActive).OrderBy(s => s.SortOrder).ToListAsync(),
            Featured = await _products.GetFeaturedAsync(6),
            Latest = await _products.GetLatestAsync(4),
            Categories = await _categories.GetActiveWithProductsAsync(),
            Process = await _context.ProcessSteps.Where(p => p.IsActive).OrderBy(p => p.SortOrder).ToListAsync(),
            Testimonials = await _context.Testimonials.Where(t => t.IsPublished).OrderByDescending(t => t.CreatedAt).Take(6).ToListAsync(),
            Faqs = await _context.FaqItems.Where(f => f.IsPublished).OrderBy(f => f.SortOrder).Take(5).ToListAsync(),
            ProductCount = await _products.CountAsync(p => p.IsPublished),
            CategoryCount = await _categories.CountAsync(c => c.IsActive)
        };
        if (model.Slides.Count == 0)
        {
            model.Slides.Add(new HeroSlide
            {
                Title = "لمعة رمل",
                TitleEn = "Lam3et Raml",
                Subtitle = "قطع ريزن فنية مصنوعة باليد",
                SubtitleEn = "Hand-poured resin art",
                ImageUrl = "/images/site/hero-1.jpg"
            });
        }
        return View(model);
    }

    public async Task<IActionResult> About()
    {
        ViewData["AboutText"] = await _settings.GetAsync(SiteSetting.Keys.BrandAbout);
        ViewData["AboutTextEn"] = await _settings.GetAsync(SiteSetting.Keys.BrandAbout + ".en");
        ViewData["StudioImage"] = "/images/site/studio-1.jpg";
        return View();
    }

    public async Task<IActionResult> Faq()
    {
        var faqs = await _context.FaqItems.Where(f => f.IsPublished).OrderBy(f => f.SortOrder).ToListAsync();
        return View(faqs);
    }

    public IActionResult Care() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}
