namespace ResinArt.Models;

/// <summary>شريحة في السلايدر الرئيسي.</summary>
public class HeroSlide
{
    public int Id { get; set; }
    public string? Eyebrow { get; set; }
    public string? EyebrowEn { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string? SubtitleEn { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? CtaText { get; set; }
    public string? CtaTextEn { get; set; }
    public string? CtaUrl { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>مرحلة في خط زمني "إزاي بنصنع القطعة".</summary>
public class ProcessStep
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DescriptionEn { get; set; } = string.Empty;
    public string IconKey { get; set; } = "pour";
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>سؤال شائع.</summary>
public class FaqItem
{
    public int Id { get; set; }
    public string Question { get; set; } = string.Empty;
    public string QuestionEn { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public string AnswerEn { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsPublished { get; set; } = true;
}

/// <summary>رأي عميل.</summary>
public class Testimonial
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public string? City { get; set; }
    public string? CityEn { get; set; }
    public int Rating { get; set; } = 5;
    public string Body { get; set; } = string.Empty;
    public string? BodyEn { get; set; }
    public string? ProductName { get; set; }
    public string? ProductNameEn { get; set; }
    public bool IsPublished { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>رسالة من صفحة تواصل معنا.</summary>
public class ContactMessage
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Subject { get; set; }
    public string Body { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
