namespace ResinArt.Services;

public class UploadResult
{
    public bool Success { get; set; }
    public string? Url { get; set; }
    public string? Error { get; set; }
}

public interface IFileUploadService
{
    Task<UploadResult> SaveImageAsync(IFormFile file, string folder = "products");
    bool IsAllowedImage(IFormFile file, out string error);
    void Delete(string? url);
}
