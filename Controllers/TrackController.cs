using Microsoft.AspNetCore.Mvc;
using ResinArt.Repositories;
using ResinArt.ViewModels;

namespace ResinArt.Controllers;

public class TrackController : Controller
{
    private readonly IOrderRepository _orders;

    public TrackController(IOrderRepository orders) => _orders = orders;

    public IActionResult Index() => View(new TrackOrderViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(string orderNumber, string phone)
    {
        var model = new TrackOrderViewModel { OrderNumber = orderNumber };
        if (string.IsNullOrWhiteSpace(orderNumber) || string.IsNullOrWhiteSpace(phone))
        {
            model.Error = "empty";
            return View(model);
        }
        var order = await _orders.GetByNumberAsync(orderNumber.Trim().ToUpper());
        var digits = new string(phone.Where(char.IsDigit).ToArray());
        var orderDigits = order == null ? "" : new string(order.Phone.Where(char.IsDigit).ToArray());
        var tail = digits.Length > 9 ? digits[^9..] : digits;
        if (order == null || !orderDigits.EndsWith(tail))
        {
            model.Error = "notfound";
            return View(model);
        }
        model.Order = order;
        return View(model);
    }
}
