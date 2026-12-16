using System.ComponentModel.DataAnnotations;
using ResinArt.Models;
using ResinArt.Services;

namespace ResinArt.ViewModels;

public class HomeViewModel
{
    public List<HeroSlide> Slides { get; set; } = new();
    public List<Product> Featured { get; set; } = new();
    public List<Product> Latest { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public List<ProcessStep> Process { get; set; } = new();
    public List<Testimonial> Testimonials { get; set; } = new();
    public List<FaqItem> Faqs { get; set; } = new();
    public int ProductCount { get; set; }
    public int CategoryCount { get; set; }
}

public class ShopViewModel
{
    public List<Product> Products { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public Category? CurrentCategory { get; set; }
    public string? Search { get; set; }
    public string Sort { get; set; } = "featured";
    public int Total => Products.Count;
}

public class ProductViewModel
{
    public Product Product { get; set; } = new();
    public List<Product> Related { get; set; } = new();
    public int DepositPercent { get; set; } = 50;
    public string WhatsAppNumber { get; set; } = "";
}

public class CartViewModel
{
    public List<CartLine> Lines { get; set; } = new();
    public decimal Subtotal { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal Total => Subtotal + ShippingFee;
    public int DepositPercent { get; set; } = 50;
    public decimal Deposit => Math.Round(Total * DepositPercent / 100m, 2);
}

public class CheckoutViewModel
{
    [Required(ErrorMessage = "val.name.required")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "val.name.length")]
    [Display(Name = "checkout.name")]
    public string CustomerName { get; set; } = "";

    [Required(ErrorMessage = "val.phone.required")]
    [RegularExpression(@"^(\+?20|0)?1[0125]\d{8}$", ErrorMessage = "val.phone.invalid")]
    [Display(Name = "checkout.phone")]
    public string Phone { get; set; } = "";

    [EmailAddress(ErrorMessage = "val.email.invalid")]
    [Display(Name = "checkout.email")]
    public string? Email { get; set; }

    [Display(Name = "checkout.city")]
    public string? City { get; set; }

    [StringLength(300, ErrorMessage = "val.address.long")]
    [Display(Name = "checkout.address")]
    public string? Address { get; set; }

    [StringLength(500, ErrorMessage = "val.notes.long")]
    [Display(Name = "checkout.notes")]
    public string? Notes { get; set; }

    public CartViewModel Cart { get; set; } = new();
}

public class ContactViewModel
{
    [Required(ErrorMessage = "val.name.required")]
    [Display(Name = "checkout.name")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "val.phone.required")]
    [RegularExpression(@"^(\+?20|0)?1[0125]\d{8}$", ErrorMessage = "val.phone.invalid")]
    [Display(Name = "checkout.phone")]
    public string Phone { get; set; } = "";

    [EmailAddress(ErrorMessage = "val.email.invalid")]
    [Display(Name = "checkout.email")]
    public string? Email { get; set; }

    [Display(Name = "contact.form.title")]
    public string? Subject { get; set; }

    [Required(ErrorMessage = "val.message.required")]
    [StringLength(1500, MinimumLength = 10, ErrorMessage = "val.message.length")]
    [Display(Name = "contact.form.title")]
    public string Body { get; set; } = "";
}

public class TrackOrderViewModel
{
    public string? OrderNumber { get; set; }
    public Order? Order { get; set; }
    public string? Error { get; set; }
}
