namespace ResinArt.Models;

/// <summary>
/// إعدادات الموقع مخزنة كأزواج مفتاح/قيمة.
/// اسم البراند والشعار والوصف كلهم هنا، فتغيير الاسم بعد اختياره = تعديل واحد من لوحة التحكم.
/// </summary>
public class SiteSetting
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Group { get; set; } = "general";
    public string? Label { get; set; }
    public string InputType { get; set; } = "text";
    public int SortOrder { get; set; }

    public static class Keys
    {
        public const string BrandName = "brand.name";
        public const string BrandTagline = "brand.tagline";
        public const string BrandLogoText = "brand.logoText";
        public const string BrandLatinName = "brand.latinName";
        public const string BrandAbout = "brand.about";
        public const string ContactPhone = "contact.phone";
        public const string WhatsAppNumber = "contact.whatsapp";
        public const string ContactEmail = "contact.email";
        public const string ContactAddress = "contact.address";
        public const string SocialInstagram = "social.instagram";
        public const string SocialFacebook = "social.facebook";
        public const string SocialTiktok = "social.tiktok";
        public const string DepositPercent = "order.depositPercent";
        public const string ShippingFee = "order.shippingFee";
        public const string FreeShippingOver = "order.freeShippingOver";
        public const string Currency = "order.currency";
        public const string DefaultTheme = "design.defaultTheme";
        public const string Announcement = "design.announcement";
        public const string AnnouncementEnabled = "design.announcementEnabled";
        public const string WorkingHours = "contact.workingHours";
    }
}
