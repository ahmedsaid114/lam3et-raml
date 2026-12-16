using System.ComponentModel.DataAnnotations;
using ResinArt.Models;

namespace ResinArt.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "val.email.invalid")]
    [EmailAddress(ErrorMessage = "val.email.invalid")]
    [Display(Name = "auth.email")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "auth.password")]
    [DataType(DataType.Password)]
    [Display(Name = "auth.password")]
    public string Password { get; set; } = "";

    [Display(Name = "auth.remember")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}

public class ChangePasswordViewModel
{
    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "auth.change.current")]
    public string CurrentPassword { get; set; } = "";

    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "auth.change.new")]
    public string NewPassword { get; set; } = "";

    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword))]
    [Display(Name = "auth.change.confirm")]
    public string ConfirmPassword { get; set; } = "";
}

public class DashboardViewModel
{
    public int ProductsCount { get; set; }
    public int PublishedProductsCount { get; set; }
    public int CategoriesCount { get; set; }
    public int OrdersCount { get; set; }
    public int PendingOrdersCount { get; set; }
    public int CustomersCount { get; set; }
    public int UnreadMessages { get; set; }
    public decimal RevenueTotal { get; set; }
    public decimal RevenueThisMonth { get; set; }
    public decimal DepositsExpected { get; set; }
    public List<Order> RecentOrders { get; set; } = new();
    public List<Product> TopProducts { get; set; } = new();
    public List<ChartPoint> OrdersByDay { get; set; } = new();
    public List<StatusSlice> StatusBreakdown { get; set; } = new();
}

public record ChartPoint(string Label, int Value, decimal Amount);
public record StatusSlice(string Label, int Value, string Color);

public class ProductFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "val.product.name")]
    [StringLength(120)]
    [Display(Name = "admin.product.name.ar")]
    public string Name { get; set; } = "";

    [StringLength(120)]
    [Display(Name = "admin.product.name.en")]
    public string? NameEn { get; set; }

    [Display(Name = "admin.product.slug")]
    public string? Slug { get; set; }

    [Required(ErrorMessage = "val.product.short")]
    [StringLength(220)]
    [Display(Name = "admin.product.short.ar")]
    public string ShortDescription { get; set; } = "";

    [StringLength(220)]
    [Display(Name = "admin.product.short.en")]
    public string? ShortDescriptionEn { get; set; }

    [Display(Name = "admin.product.desc.ar")]
    public string? Description { get; set; }

    [Display(Name = "admin.product.desc.en")]
    public string? DescriptionEn { get; set; }

    [Display(Name = "admin.product.materials.ar")]
    public string? Materials { get; set; }

    [Display(Name = "admin.product.materials.en")]
    public string? MaterialsEn { get; set; }

    [Display(Name = "admin.product.care.ar")]
    public string? CareNote { get; set; }

    [Display(Name = "admin.product.care.en")]
    public string? CareNoteEn { get; set; }

    [Required(ErrorMessage = "val.product.category")]
    [Display(Name = "admin.product.category")]
    public int CategoryId { get; set; }

    [Range(0, 1000000, ErrorMessage = "val.price.range")]
    [Display(Name = "admin.product.basePrice")]
    public decimal BasePrice { get; set; }

    [Display(Name = "admin.product.featured")]
    public bool IsFeatured { get; set; }

    [Display(Name = "admin.product.published")]
    public bool IsPublished { get; set; } = true;

    [Display(Name = "admin.product.colorChoice")]
    public bool AllowColorChoice { get; set; } = true;

    [Display(Name = "admin.product.engraving")]
    public bool AllowEngraving { get; set; } = true;

    [Display(Name = "admin.product.photoAddOn")]
    public bool AllowPhotoAddOn { get; set; }

    [Range(0, 100000, ErrorMessage = "val.price.range")]
    [Display(Name = "admin.product.photoPrice")]
    public decimal PhotoAddOnPrice { get; set; }

    [Display(Name = "admin.product.engravingHint")]
    public string? EngravingHint { get; set; }

    [Display(Name = "admin.product.engravingHint")]
    public string? EngravingHintEn { get; set; }

    [Display(Name = "admin.product.sort")]
    public int SortOrder { get; set; }

    public List<Category> Categories { get; set; } = new();
    public List<ProductSize> Sizes { get; set; } = new();
    public List<ProductImage> Images { get; set; } = new();
    public List<ProductColorOption> Colors { get; set; } = new();
    public List<IFormFile>? NewImages { get; set; }

    /// <summary>أوامر الصور (تحريك/حذف) بتيجي من نفس فورم المنتج، لأن فورم جوه فورم مش صالح في HTML.</summary>
    public string? ImageAction { get; set; }
}

public class SettingsPageViewModel
{
    public Dictionary<string, string> Values { get; set; } = new();
    public List<SiteSetting> Rows { get; set; } = new();
}

public class OrderDetailsViewModel
{
    public Order Order { get; set; } = new();
    public string? WhatsAppUrl { get; set; }
}
