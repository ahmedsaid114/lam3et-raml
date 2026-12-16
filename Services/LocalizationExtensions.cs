using System.Globalization;
using ResinArt.Models;

namespace ResinArt.Services;

/// <summary>
/// بتختار الحقل العربي أو الإنجليزي حسب لغة الطلب الحالية.
/// لو النص الإنجليزي فاضي بترجع العربي عشان الصفحة متبقاش فيها فراغ.
/// </summary>
public static class LocalizationExtensions
{
    public static bool IsArabic =>
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("ar", StringComparison.OrdinalIgnoreCase);

    private static string Pick(string? ar, string? en) =>
        IsArabic ? (ar ?? string.Empty) : (string.IsNullOrWhiteSpace(en) ? (ar ?? string.Empty) : en!);

    public static string LocalizedName(this Product p) => Pick(p.Name, p.NameEn);
    public static string LocalizedShortDescription(this Product p) => Pick(p.ShortDescription, p.ShortDescriptionEn);
    public static string LocalizedDescription(this Product p) => Pick(p.Description, p.DescriptionEn);
    public static string LocalizedMaterials(this Product p) => Pick(p.Materials, p.MaterialsEn);
    public static string LocalizedCareNote(this Product p) => Pick(p.CareNote, p.CareNoteEn);
    public static string LocalizedEngravingHint(this Product p) => Pick(p.EngravingHint, p.EngravingHintEn);

    public static string LocalizedName(this Category c) => Pick(c.Name, c.NameEn);
    public static string LocalizedShortDescription(this Category c) => Pick(c.ShortDescription, c.ShortDescriptionEn);
    public static string LocalizedDescription(this Category c) => Pick(c.Description, c.DescriptionEn);

    public static string LocalizedLabel(this ProductSize s) => Pick(s.Label, s.LabelEn);
    public static string LocalizedName(this ProductColorOption o) => Pick(o.Name, o.NameEn);

    public static string LocalizedEyebrow(this HeroSlide s) => Pick(s.Eyebrow, s.EyebrowEn);
    public static string LocalizedTitle(this HeroSlide s) => Pick(s.Title, s.TitleEn);
    public static string LocalizedSubtitle(this HeroSlide s) => Pick(s.Subtitle, s.SubtitleEn);
    public static string LocalizedCta(this HeroSlide s) => Pick(s.CtaText, s.CtaTextEn);

    public static string LocalizedTitle(this ProcessStep s) => Pick(s.Title, s.TitleEn);
    public static string LocalizedDescription(this ProcessStep s) => Pick(s.Description, s.DescriptionEn);

    public static string LocalizedQuestion(this FaqItem f) => Pick(f.Question, f.QuestionEn);
    public static string LocalizedAnswer(this FaqItem f) => Pick(f.Answer, f.AnswerEn);

    public static string LocalizedName(this Testimonial t) => Pick(t.Name, t.NameEn);
    public static string LocalizedCity(this Testimonial t) => Pick(t.City, t.CityEn);
    public static string LocalizedBody(this Testimonial t) => Pick(t.Body, t.BodyEn);
    public static string LocalizedProductName(this Testimonial t) => Pick(t.ProductName, t.ProductNameEn);
}
