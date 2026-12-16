using System.Globalization;
using System.Text;
using ResinArt.Models;
using ResinArt.Repositories;
using ResinArt.ViewModels;

namespace ResinArt.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orders;

    public OrderService(IOrderRepository orders)
    {
        _orders = orders;
    }

    public async Task<Order> CreateOrderAsync(CheckoutViewModel form, List<CartLine> lines, int depositPercent, decimal shippingFee)
    {
        var subtotal = lines.Sum(l => l.LineTotal);
        var total = subtotal + shippingFee;
        var order = new Order
        {
            OrderNumber = await _orders.GenerateOrderNumberAsync(),
            CustomerName = form.CustomerName.Trim(),
            Phone = form.Phone.Trim(),
            Email = form.Email?.Trim(),
            City = form.City?.Trim(),
            Address = form.Address?.Trim(),
            Notes = form.Notes?.Trim(),
            Subtotal = subtotal,
            ShippingFee = shippingFee,
            Total = total,
            DepositPercent = depositPercent,
            DepositAmount = Math.Round(total * depositPercent / 100m, 2),
            Status = OrderStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            Items = lines.Select(l => new OrderItem
            {
                ProductId = l.ProductId,
                ProductName = l.ProductName,
                ProductNameEn = l.ProductNameEn,
                SizeLabel = l.SizeLabel,
                SizeLabelEn = l.SizeLabelEn,
                ColorName = l.ColorName,
                EngravingText = l.EngravingText,
                PhotoAddOn = l.PhotoAddOn,
                PhotoAddOnPrice = l.PhotoAddOnPrice,
                UnitPrice = l.UnitPrice,
                Quantity = l.Quantity,
                ImageUrl = l.ImageUrl
            }).ToList()
        };
        await _orders.AddAsync(order);
        await _orders.SaveChangesAsync();
        return order;
    }

    public string BuildOrderText(Order order, string brandName)
    {
        var sb = new StringBuilder();
        var english = !LocalizationExtensions.IsArabic;
        sb.AppendLine(english ? $"New order from {brandName}" : $"طلب جديد من {brandName}");
        sb.AppendLine(english ? $"Order: {order.OrderNumber}" : $"رقم الطلب: {order.OrderNumber}");
        sb.AppendLine(english ? $"Name: {order.CustomerName}" : $"الاسم: {order.CustomerName}");
        sb.AppendLine(english ? $"Mobile: {order.Phone}" : $"الموبايل: {order.Phone}");
        if (!string.IsNullOrWhiteSpace(order.City)) sb.AppendLine(english ? $"City: {order.City}" : $"المدينة: {order.City}");
        sb.AppendLine("—————");
        foreach (var item in order.Items)
        {
            var details = new List<string>();
            var sizeLabel = english && !string.IsNullOrWhiteSpace(item.SizeLabelEn) ? item.SizeLabelEn : item.SizeLabel;
            if (!string.IsNullOrWhiteSpace(sizeLabel)) details.Add(sizeLabel!);
            if (!string.IsNullOrWhiteSpace(item.ColorName)) details.Add((english ? "colour: " : "لون: ") + item.ColorName);
            if (!string.IsNullOrWhiteSpace(item.EngravingText)) details.Add((english ? "engraving: " : "نقش: ") + item.EngravingText);
            if (item.PhotoAddOn) details.Add(english ? "photo add-on" : "إضافة صورة");
            var itemName = english && !string.IsNullOrWhiteSpace(item.ProductNameEn) ? item.ProductNameEn! : item.ProductName;
            sb.AppendLine($"• {itemName} × {item.Quantity}");
            if (details.Count > 0) sb.AppendLine("   " + string.Join(" | ", details));
            sb.AppendLine("   " + Money(item.LineTotal, english));
        }
        sb.AppendLine("—————");
        sb.AppendLine(english ? $"Total: {Money(order.Total, english)}" : $"الإجمالي: {Money(order.Total, english)}");
        if (order.ShippingFee > 0) sb.AppendLine(english ? $"(including shipping {Money(order.ShippingFee, english)})" : $"(منها شحن {Money(order.ShippingFee, english)})");
        sb.AppendLine(english
            ? $"Deposit due {order.DepositPercent}%: {Money(order.DepositAmount, english)}"
            : $"العربون المطلوب {order.DepositPercent}%: {Money(order.DepositAmount, english)}");
        if (!string.IsNullOrWhiteSpace(order.Notes)) sb.AppendLine((english ? "Notes: " : "ملاحظات: ") + order.Notes);
        sb.AppendLine(english ? $"Reference: {order.OrderNumber}" : $"رقم المتابعة: {order.OrderNumber}");
        return sb.ToString();
    }

    public string BuildWhatsAppUrl(Order order, string phone, string brandName)
    {
        var digits = new string(phone.Where(char.IsDigit).ToArray());
        var text = Uri.EscapeDataString(BuildOrderText(order, brandName));
        return $"https://wa.me/{digits}?text={text}";
    }

    private static string Money(decimal value, bool english) =>
        value.ToString("N0", new CultureInfo("en-US")) + (english ? " EGP" : " ج.م");
}
