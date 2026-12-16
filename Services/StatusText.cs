using ResinArt.Models;

namespace ResinArt.Services;

/// <summary>
/// مفاتيح الترجمة لحالة الطلب مكتوبة في الـ resx بحروف صغيرة في أول الكلمة
/// (order.status.pending)، بينما ToString() بيرجّع Pending. الدالة دي بتوصل الاتنين.
/// </summary>
public static class StatusText
{
    public static string Key(OrderStatus status) => Key(status.ToString());

    public static string Key(string status)
    {
        if (string.IsNullOrEmpty(status)) return status;
        return "order.status." + char.ToLowerInvariant(status[0]) + status[1..];
    }
}
