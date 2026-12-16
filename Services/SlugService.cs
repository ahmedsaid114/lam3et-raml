using System.Text;

namespace ResinArt.Services;

/// <summary>بيحوّل الاسم العربي لـ slug لاتيني مقروء، عشان الروابط تفضل نظيفة.</summary>
public class SlugService : ISlugService
{
    private static readonly Dictionary<char, string> Map = new()
    {
        ['ا'] = "a", ['أ'] = "a", ['إ'] = "e", ['آ'] = "aa", ['ب'] = "b", ['ت'] = "t", ['ث'] = "th",
        ['ج'] = "g", ['ح'] = "h", ['خ'] = "kh", ['د'] = "d", ['ذ'] = "z", ['ر'] = "r", ['ز'] = "z",
        ['س'] = "s", ['ش'] = "sh", ['ص'] = "s", ['ض'] = "d", ['ط'] = "t", ['ظ'] = "z", ['ع'] = "a",
        ['غ'] = "gh", ['ف'] = "f", ['ق'] = "q", ['ك'] = "k", ['ل'] = "l", ['م'] = "m", ['ن'] = "n",
        ['ه'] = "h", ['و'] = "w", ['ي'] = "y", ['ى'] = "a", ['ة'] = "a", ['ء'] = "", ['ئ'] = "e",
        ['ؤ'] = "o", ['ﻻ'] = "la", ['٠'] = "0", ['١'] = "1", ['٢'] = "2", ['٣'] = "3", ['٤'] = "4",
        ['٥'] = "5", ['٦'] = "6", ['٧'] = "7", ['٨'] = "8", ['٩'] = "9"
    };

    public string Slugify(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return "item";
        var sb = new StringBuilder();
        foreach (var ch in input.Trim().ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(ch) && ch < 128) { sb.Append(ch); continue; }
            if (Map.TryGetValue(ch, out var mapped)) { sb.Append(mapped); continue; }
            if (ch is ' ' or '-' or '_' or '/' or '×' or '،') sb.Append('-');
        }
        var slug = string.Join('-', sb.ToString().Split('-', StringSplitOptions.RemoveEmptyEntries));
        return string.IsNullOrWhiteSpace(slug) ? "item" : slug;
    }

    public string EnsureUnique(string slug, Func<string, bool> exists)
    {
        if (!exists(slug)) return slug;
        var i = 2;
        while (exists($"{slug}-{i}")) i++;
        return $"{slug}-{i}";
    }
}
