using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResinArt.Data;
using ResinArt.Models;
using ResinArt.Services;

namespace ResinArt.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ContentController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IFileUploadService _uploads;

    public ContentController(ApplicationDbContext context, IFileUploadService uploads)
    {
        _context = context;
        _uploads = uploads;
    }

    [HttpGet]
    public async Task<IActionResult> Slides()
    {
        var slides = await _context.HeroSlides.OrderBy(s => s.SortOrder).ToListAsync();
        return View(slides);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSlide(HeroSlide form, IFormFile? image)
    {
        var slide = form.Id > 0 ? await _context.HeroSlides.FindAsync(form.Id) : new HeroSlide();
        if (slide == null) return NotFound();

        slide.Eyebrow = form.Eyebrow;
        slide.EyebrowEn = form.EyebrowEn;
        slide.Title = form.Title;
        slide.TitleEn = form.TitleEn;
        slide.Subtitle = form.Subtitle;
        slide.SubtitleEn = form.SubtitleEn;
        slide.CtaText = form.CtaText;
        slide.CtaTextEn = form.CtaTextEn;
        slide.CtaUrl = form.CtaUrl;
        slide.SortOrder = form.SortOrder;
        slide.IsActive = form.IsActive;
        if (image != null)
        {
            var result = await _uploads.SaveImageAsync(image, "hero");
            if (result.Success && result.Url != null) slide.ImageUrl = result.Url;
        }
        if (form.Id == 0) _context.HeroSlides.Add(slide);
        await _context.SaveChangesAsync();
        TempData["AdminMessage"] = "saved";
        return RedirectToAction(nameof(Slides));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSlide(int id)
    {
        var slide = await _context.HeroSlides.FindAsync(id);
        if (slide != null)
        {
            _context.HeroSlides.Remove(slide);
            await _context.SaveChangesAsync();
            TempData["AdminMessage"] = "deleted";
        }
        return RedirectToAction(nameof(Slides));
    }

    [HttpGet]
    public async Task<IActionResult> Process()
    {
        var steps = await _context.ProcessSteps.OrderBy(s => s.SortOrder).ToListAsync();
        return View(steps);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveProcess(ProcessStep form)
    {
        var step = form.Id > 0 ? await _context.ProcessSteps.FindAsync(form.Id) : new ProcessStep();
        if (step == null) return NotFound();
        step.Title = form.Title;
        step.TitleEn = form.TitleEn;
        step.Description = form.Description;
        step.DescriptionEn = form.DescriptionEn;
        step.IconKey = form.IconKey;
        step.SortOrder = form.SortOrder;
        step.IsActive = form.IsActive;
        if (form.Id == 0) _context.ProcessSteps.Add(step);
        await _context.SaveChangesAsync();
        TempData["AdminMessage"] = "saved";
        return RedirectToAction(nameof(Process));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProcess(int id)
    {
        var step = await _context.ProcessSteps.FindAsync(id);
        if (step != null)
        {
            _context.ProcessSteps.Remove(step);
            await _context.SaveChangesAsync();
            TempData["AdminMessage"] = "deleted";
        }
        return RedirectToAction(nameof(Process));
    }

    [HttpGet]
    public async Task<IActionResult> Faqs()
    {
        var faqs = await _context.FaqItems.OrderBy(f => f.SortOrder).ToListAsync();
        return View(faqs);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveFaq(FaqItem form)
    {
        var faq = form.Id > 0 ? await _context.FaqItems.FindAsync(form.Id) : new FaqItem();
        if (faq == null) return NotFound();
        faq.Question = form.Question;
        faq.QuestionEn = form.QuestionEn;
        faq.Answer = form.Answer;
        faq.AnswerEn = form.AnswerEn;
        faq.SortOrder = form.SortOrder;
        faq.IsPublished = form.IsPublished;
        if (form.Id == 0) _context.FaqItems.Add(faq);
        await _context.SaveChangesAsync();
        TempData["AdminMessage"] = "saved";
        return RedirectToAction(nameof(Faqs));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteFaq(int id)
    {
        var faq = await _context.FaqItems.FindAsync(id);
        if (faq != null)
        {
            _context.FaqItems.Remove(faq);
            await _context.SaveChangesAsync();
            TempData["AdminMessage"] = "deleted";
        }
        return RedirectToAction(nameof(Faqs));
    }

    [HttpGet]
    public async Task<IActionResult> Testimonials()
    {
        var items = await _context.Testimonials.OrderByDescending(t => t.CreatedAt).ToListAsync();
        return View(items);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveTestimonial(Testimonial form)
    {
        var item = form.Id > 0 ? await _context.Testimonials.FindAsync(form.Id) : new Testimonial();
        if (item == null) return NotFound();
        item.Name = form.Name;
        item.NameEn = form.NameEn;
        item.City = form.City;
        item.CityEn = form.CityEn;
        item.Rating = Math.Clamp(form.Rating, 1, 5);
        item.Body = form.Body;
        item.BodyEn = form.BodyEn;
        item.ProductName = form.ProductName;
        item.ProductNameEn = form.ProductNameEn;
        item.IsPublished = form.IsPublished;
        if (form.Id == 0) _context.Testimonials.Add(item);
        await _context.SaveChangesAsync();
        TempData["AdminMessage"] = "saved";
        return RedirectToAction(nameof(Testimonials));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteTestimonial(int id)
    {
        var item = await _context.Testimonials.FindAsync(id);
        if (item != null)
        {
            _context.Testimonials.Remove(item);
            await _context.SaveChangesAsync();
            TempData["AdminMessage"] = "deleted";
        }
        return RedirectToAction(nameof(Testimonials));
    }
}
