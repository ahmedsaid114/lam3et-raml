using Microsoft.AspNetCore.Identity;

namespace ResinArt.Models;

/// <summary>حساب المستخدم (المدير أو العميل المسجل). يورث IdentityUser.</summary>
public class AppUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string? City { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
