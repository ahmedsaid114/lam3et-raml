using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResinArt.Models;
using ResinArt.Repositories;
using ResinArt.Services;
using ResinArt.ViewModels;

namespace ResinArt.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class OrdersController : Controller
{
    private readonly IOrderRepository _orders;
    private readonly IOrderService _orderService;
    private readonly ISettingsService _settings;

    public OrdersController(IOrderRepository orders, IOrderService orderService, ISettingsService settings)
    {
        _orders = orders;
        _orderService = orderService;
        _settings = settings;
    }

    [HttpGet]
    public async Task<IActionResult> Index(OrderStatus? status, string? search)
    {
        var orders = await _orders.GetWithItemsAsync(status, search);
        ViewData["Status"] = status;
        ViewData["Search"] = search;
        return View(orders);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var order = await _orders.GetWithItemsByIdAsync(id);
        if (order == null) return NotFound();
        var brand = await _settings.GetAsync(SiteSetting.Keys.BrandName, "لمعة رمل");
        var whatsapp = await _settings.GetAsync(SiteSetting.Keys.WhatsAppNumber, "201000000000");
        return View(new OrderDetailsViewModel
        {
            Order = order,
            WhatsAppUrl = _orderService.BuildWhatsAppUrl(order, whatsapp, brand)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, OrderStatus status, string? adminNote)
    {
        var order = await _orders.GetByIdAsync(id);
        if (order == null) return NotFound();
        order.Status = status;
        order.AdminNote = adminNote;
        order.UpdatedAt = DateTime.UtcNow;
        _orders.Update(order);
        await _orders.SaveChangesAsync();
        TempData["AdminMessage"] = "saved";
        return RedirectToAction(nameof(Details), new { id });
    }
}
