namespace ResinArt.Services;

public interface ISlugService
{
    string Slugify(string input);
    string EnsureUnique(string slug, Func<string, bool> exists);
}
