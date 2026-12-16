using ResinArt.Models;

namespace ResinArt.Services;

/// <summary>قراءة وكتابة إعدادات الموقع (اسم البراند، الواتساب، العربون...).</summary>
public interface ISettingsService
{
    Task<string> GetAsync(string key, string fallback = "");
    Task<int> GetIntAsync(string key, int fallback = 0);
    Task<decimal> GetDecimalAsync(string key, decimal fallback = 0);
    Task<bool> GetBoolAsync(string key, bool fallback = false);
    Task<Dictionary<string, string>> GetAllAsync();
    Task<List<SiteSetting>> GetAllRowsAsync();
    Task SetAsync(string key, string value);
    Task SetManyAsync(Dictionary<string, string> values);
    Task SaveAsync();
    Task ResetCacheAsync();
}
