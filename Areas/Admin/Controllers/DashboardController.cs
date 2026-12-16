using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResinArt.Data;
using ResinArt.Models;
using ResinArt.ViewModels;

namespace ResinArt.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<AppUser> _userManager;

    public DashboardController(ApplicationDbContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var since = DateTime.UtcNow.AddDays(-7).Date;
        var orders = await _context.Orders.Include(o => o.Items).ToListAsync();
        var valid = orders.Where(o => o.Status != OrderStatus.Cancelled).ToList();

        var model = new DashboardViewModel
        {
            ProductsCount = await _context.Products.CountAsync(),
            PublishedProductsCount = await _context.Products.CountAsync(p => p.IsPublished),
            CategoriesCount = await _context.Categories.CountAsync(),
            OrdersCount = orders.Count,
            PendingOrdersCount = orders.Count(o => o.Status == OrderStatus.Pending),
            CustomersCount = orders.Select(o => o.Phone).Distinct().Count(),
            UnreadMessages = await _context.ContactMessages.CountAsync(m => !m.IsRead),
            RevenueTotal = valid.Sum(o => o.Total),
            RevenueThisMonth = valid.Where(o => o.CreatedAt.Month == DateTime.UtcNow.Month && o.CreatedAt.Year == DateTime.UtcNow.Year).Sum(o => o.Total),
            DepositsExpected = valid.Where(o => o.Status != OrderStatus.Delivered).Sum(o => o.DepositAmount),
            RecentOrders = orders.OrderByDescending(o => o.CreatedAt).Take(6).ToList(),
            TopProducts = await _context.Products.Include(p => p.Images).Include(p => p.Category)
                .OrderByDescending(p => p.Views).Take(4).ToListAsync()
        };

        for (var day = 0; day < 7; day++)
        {
            var date = since.AddDays(day);
            var dayOrders = valid.Where(o => o.CreatedAt.Date == date).ToList();
            model.OrdersByDay.Add(new ChartPoint(date.ToString("dd/MM"), dayOrders.Count, dayOrders.Sum(o => o.Total)));
        }

        var colors = new[] { "#C8963E", "#087E8B", "#0B3954", "#6B4E9B", "#2E8B57", "#D98AA3", "#8A8A8A" };
        var index = 0;
        foreach (var group in orders.GroupBy(o => o.Status).OrderBy(g => g.Key))
            model.StatusBreakdown.Add(new StatusSlice(group.Key.ToString(), group.Count(), colors[index++ % colors.Length]));

        ViewData["AdminName"] = User.Identity?.Name;
        return View(model);
    }
}
