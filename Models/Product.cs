namespace ResinArt.Models;

/// <summary>قطعة ريزن معروضة في المتجر. كل حقل نصي ليه نسخة عربي ونسخة إنجليزي.</summary>
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string ShortDescriptionEn { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? DescriptionEn { get; set; }
    public string? Materials { get; set; }
    public string? MaterialsEn { get; set; }
    public string? CareNote { get; set; }
    public string? CareNoteEn { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    /// <summary>أقل سعر بين المقاسات، بيظهر في الكارد وفي الترتيب.</summary>
    public decimal BasePrice { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsPublished { get; set; } = true;
    public bool AllowEngraving { get; set; } = true;
    public bool AllowColorChoice { get; set; } = true;
    public bool AllowPhotoAddOn { get; set; }

    /// <summary>قطعة كبيرة بتتصنع بالطلب (شطرنج، طرابيزات): بتحتاج مدة تنفيذ أطول ومسار استفسار قبل التأكيد.</summary>
    public bool IsMadeToOrder { get; set; }
    public int LeadTimeDays { get; set; } = 10;
    public decimal PhotoAddOnPrice { get; set; }
    public string? EngravingHint { get; set; }
    public string? EngravingHintEn { get; set; }
    public int SortOrder { get; set; }
    public int Views { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    public ICollection<ProductSize> Sizes { get; set; } = new List<ProductSize>();
    public ICollection<ProductColorOption> ColorOptions { get; set; } = new List<ProductColorOption>();

    public string PrimaryImageUrl => Images.OrderBy(i => i.SortOrder).FirstOrDefault()?.Url ?? "/images/site/placeholder.svg";
}

/// <summary>مقاس القطعة وسعرها.</summary>
public class ProductSize
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public string Label { get; set; } = string.Empty;
    public string? LabelEn { get; set; }
    public decimal Price { get; set; }
    public int SortOrder { get; set; }
    public bool IsDefault { get; set; }
}

/// <summary>صورة من صور القطعة.</summary>
public class ProductImage
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public int SortOrder { get; set; }
}

/// <summary>لون متاح للقطعة (تدرج البحر، الأخضر الزمردي...).</summary>
public class ProductColorOption
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public string Hex { get; set; } = "#087E8B";
    public int SortOrder { get; set; }
}
