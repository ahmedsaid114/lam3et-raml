namespace ResinArt.Services;

/// <summary>حفظ صور المنتجات في wwwroot/uploads مع تحقق من النوع والحجم.</summary>
public class FileUploadService : IFileUploadService
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".gif", ".avif" };
    private static readonly string[] AllowedContentTypes = { "image/jpeg", "image/png", "image/webp", "image/gif", "image/avif" };
    private const long MaxBytes = 8 * 1024 * 1024;
    private readonly IWebHostEnvironment _env;

    public FileUploadService(IWebHostEnvironment env) => _env = env;

    public bool IsAllowedImage(IFormFile file, out string error)
    {
        error = string.Empty;
        if (file == null || file.Length == 0) { error = "الملف فاضي، اختار صورة تانية."; return false; }
        if (file.Length > MaxBytes) { error = "الصورة أكبر من 8 ميجا. صغّرها وحاول تاني."; return false; }
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext)) { error = "الامتداد مش مدعوم. المسموح: jpg, png, webp, gif, avif."; return false; }
        if (!AllowedContentTypes.Contains(file.ContentType.ToLowerInvariant()))
        {
            error = "الملف مش صورة. اختار صورة jpg أو png أو webp.";
            return false;
        }
        return true;
    }

    public async Task<UploadResult> SaveImageAsync(IFormFile file, string folder = "products")
    {
        if (!IsAllowedImage(file, out var error)) return new UploadResult { Success = false, Error = error };

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var name = $"{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..8]}{ext}";
        var relativeDir = Path.Combine("uploads", folder);
        var absoluteDir = Path.Combine(_env.WebRootPath, relativeDir);
        Directory.CreateDirectory(absoluteDir);
        var absolutePath = Path.Combine(absoluteDir, name);

        await using (var stream = new FileStream(absolutePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }
        return new UploadResult { Success = true, Url = "/" + Path.Combine(relativeDir, name).Replace('\\', '/') };
    }

    public void Delete(string? url)
    {
        if (string.IsNullOrWhiteSpace(url) || !url.StartsWith("/uploads/")) return;
        var path = Path.Combine(_env.WebRootPath, url.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(path)) File.Delete(path);
    }
}
