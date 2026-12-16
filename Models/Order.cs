namespace ResinArt.Models;

public enum OrderStatus
{
    Pending = 0,        // طلب جديد
    Confirmed = 1,      // تم التأكيد
    InProduction = 2,   // تحت التنفيذ
    Ready = 3,          // جاهز للتسليم
    Shipped = 4,        // تم الشحن
    Delivered = 5,      // تم التسليم
    Cancelled = 6       // ملغي
}

/// <summary>طلب عميل. الدفع عبر واتساب مع عربون 50%.</summary>
public class Order
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? City { get; set; }
    public string? Address { get; set; }
    public string? Notes { get; set; }
    public string? UserId { get; set; }
    public AppUser? User { get; set; }

    public decimal Subtotal { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal Total { get; set; }
    public decimal DepositAmount { get; set; }
    public int DepositPercent { get; set; } = 50;

    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public string? AdminNote { get; set; }
    public bool WhatsAppHandoff { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

    public string StatusLabel => Status switch
    {
        OrderStatus.Pending => "جديد",
        OrderStatus.Confirmed => "تم التأكيد",
        OrderStatus.InProduction => "تحت التنفيذ",
        OrderStatus.Ready => "جاهز للتسليم",
        OrderStatus.Shipped => "تم الشحن",
        OrderStatus.Delivered => "تم التسليم",
        OrderStatus.Cancelled => "ملغي",
        _ => "غير معروف"
    };
}

/// <summary>سطر داخل الطلب، بيحفظ نسخة من بيانات القطعة وقت الطلب.</summary>
public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int? ProductId { get; set; }
    public Product? Product { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductNameEn { get; set; }
    public string? SizeLabel { get; set; }
    public string? SizeLabelEn { get; set; }
    public string? ColorName { get; set; }
    public string? ColorNameEn { get; set; }
    public string? EngravingText { get; set; }
    public bool PhotoAddOn { get; set; }
    public decimal PhotoAddOnPrice { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; } = 1;
    public string? ImageUrl { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;
}
