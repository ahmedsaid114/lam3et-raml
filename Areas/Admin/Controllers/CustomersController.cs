using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResinArt.Data;

namespace ResinArt.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CustomersController : Controller
{
    private readonly ApplicationDbContext _context;

    public CustomersController(ApplicationDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> Index(string? search)
    {
        var orders = await _context.Orders.Include(o => o.Items).ToListAsync();
        var customers = orders
            .GroupBy(o => o.Phone)
            .Select(g => new CustomerRow
            {
                Name = g.OrderByDescending(o => o.CreatedAt).First().CustomerName,
                Phone = g.Key,
                City = g.OrderByDescending(o => o.CreatedAt).First().City,
                Orders = g.Count(),
                Spent = g.Where(o => o.Status != Models.OrderStatus.Cancelled).Sum(o => o.Total),
                Since = g.Min(o => o.CreatedAt)
            })
            .OrderByDescending(c => c.Spent)
            .ToList();

        if (!string.IsNullOrWhiteSpace(search))
            customers = customers.Where(c => c.Name.Contains(search) || c.Phone.Contains(search)).ToList();

        ViewData["Search"] = search;
        return View(customers);
    }

    public class CustomerRow
    {
        public string Name { get; set; } = "";
        public string Phone { get; set; } = "";
        public string? City { get; set; }
        public int Orders { get; set; }
        public decimal Spent { get; set; }
        public DateTime Since { get; set; }
    }
}
