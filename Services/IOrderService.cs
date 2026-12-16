using ResinArt.Models;
using ResinArt.ViewModels;

namespace ResinArt.Services;

public interface IOrderService
{
    Task<Order> CreateOrderAsync(CheckoutViewModel form, List<CartLine> lines, int depositPercent, decimal shippingFee);
    string BuildWhatsAppUrl(Order order, string phone, string brandName);
    string BuildOrderText(Order order, string brandName);
}
