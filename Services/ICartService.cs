namespace ResinArt.Services;

/// <summary>سطر في السلة. مخزن في السيشن، مش في قاعدة البيانات.</summary>
public class CartLine
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductNameEn { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public int? SizeId { get; set; }
    public string? SizeLabel { get; set; }
    public string? SizeLabelEn { get; set; }
    public string? ColorName { get; set; }
    public string? ColorNameEn { get; set; }
    public string? EngravingText { get; set; }
    public bool PhotoAddOn { get; set; }
    public decimal PhotoAddOnPrice { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal LineTotal => UnitPrice * Quantity;

    /// <summary>مفتاح بيميز السطر لو نفس القطعة اتضافت بتخصيص مختلف.</summary>
    public string Key => $"{ProductId}-{SizeId}-{ColorName}-{EngravingText}-{PhotoAddOn}";

    public string LocalizedName => Services.LocalizationExtensions.IsArabic || string.IsNullOrWhiteSpace(ProductNameEn) ? ProductName : ProductNameEn!;
    public string LocalizedSize => Services.LocalizationExtensions.IsArabic || string.IsNullOrWhiteSpace(SizeLabelEn) ? (SizeLabel ?? "") : SizeLabelEn!;
}

public interface ICartService
{
    List<CartLine> GetLines();
    int Count { get; }
    decimal Subtotal { get; }
    void Add(CartLine line);
    void UpdateQuantity(string key, int quantity);
    void Remove(string key);
    void Clear();
}
