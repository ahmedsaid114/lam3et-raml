using Microsoft.AspNetCore.Mvc;
using ResinArt.Models;
using ResinArt.Repositories;
using ResinArt.Services;
using ResinArt.Services.Payments;
using ResinArt.ViewModels;

namespace ResinArt.Controllers;

public class CheckoutController : Controller
{
    private readonly ICartService _cart;
    private readonly IOrderService _orders;
    private readonly IOrderRepository _orderRepository;
    private readonly ISettingsService _settings;
    private readonly IPaymentProvider _payments;

    public CheckoutController(ICartService cart, IOrderService orders, IOrderRepository orderRepository,
        ISettingsService settings, IPaymentProvider payments)
    {
        _cart = cart;
        _orders = orders;
        _orderRepository = orderRepository;
        _settings = settings;
        _payments = payments;
    }

    private async Task<CartViewModel> BuildCartAsync()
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

    public async Task<IActionResult> Index()
    {
        if (_cart.Count == 0) return RedirectToAction("Index", "Cart");
        return View(new CheckoutViewModel { Cart = await BuildCartAsync() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CheckoutViewModel form)
    {
        if (_cart.Count == 0) return RedirectToAction("Index", "Cart");

        form.Cart = await BuildCartAsync();
        if (!ModelState.IsValid) return View(form);

        var deposit = await _settings.GetIntAsync(SiteSetting.Keys.DepositPercent, 50);
        var order = await _orders.CreateOrderAsync(form, _cart.GetLines(), deposit, form.Cart.ShippingFee);
        _cart.Clear();

        // لو بوابة دفع متظبطة، بنحوّل العميل عليها. دلوقتي مقفولة، فالطلب بيكمل على واتساب.
        if (_payments.IsEnabled)
        {
            var payment = await _payments.CreatePaymentAsync(new PaymentRequest(
                order.OrderNumber, order.DepositAmount, "EGP", order.CustomerName, order.Phone, "deposit"));
            if (payment.Status == PaymentStatus.Pending && !string.IsNullOrWhiteSpace(payment.RedirectUrl))
                return Redirect(payment.RedirectUrl!);
        }

        return RedirectToAction(nameof(Success), new { id = order.Id });
    }

    public async Task<IActionResult> Success(int id)
    {
        var order = await _orderRepository.GetWithItemsByIdAsync(id);
        if (order == null) return NotFound();
        var brand = await _settings.GetAsync(SiteSetting.Keys.BrandName, "لمعة رمل");
        var whatsapp = await _settings.GetAsync(SiteSetting.Keys.WhatsAppNumber, "201000000000");
        ViewData["WhatsAppUrl"] = _orders.BuildWhatsAppUrl(order, whatsapp, brand);
        return View(order);
    }
}
