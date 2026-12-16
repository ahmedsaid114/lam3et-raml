using Microsoft.EntityFrameworkCore;
using ResinArt.Data;
using ResinArt.Models;

namespace ResinArt.Services;

public class SettingsService : ISettingsService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<SettingsService> _logger;
    private static Dictionary<string, string>? _cache;
    private static readonly SemaphoreSlim _lock = new(1, 1);

    public SettingsService(ApplicationDbContext context, ILogger<SettingsService> logger)
    {
        _context = context;
        _logger = logger;
    }

    private async Task<Dictionary<string, string>> LoadAsync()
    {
        if (_cache != null) return _cache;
        await _lock.WaitAsync();
        try
        {
            if (_cache != null) return _cache;
            _cache = await _context.SiteSettings.AsNoTracking()
                .ToDictionaryAsync(s => s.Key, s => s.Value);
            return _cache;
        }
        finally { _lock.Release(); }
    }

    public async Task<string> GetAsync(string key, string fallback = "")
    {
        var all = await LoadAsync();
        return all.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value) ? value : fallback;
    }

    public async Task<int> GetIntAsync(string key, int fallback = 0) =>
        int.TryParse(await GetAsync(key, fallback.ToString()), out var v) ? v : fallback;

    public async Task<decimal> GetDecimalAsync(string key, decimal fallback = 0) =>
        decimal.TryParse(await GetAsync(key, fallback.ToString()), out var v) ? v : fallback;

    public async Task<bool> GetBoolAsync(string key, bool fallback = false) =>
        bool.TryParse(await GetAsync(key, fallback.ToString()), out var v) ? v : fallback;

    public async Task<Dictionary<string, string>> GetAllAsync() => new(await LoadAsync());

    public Task<List<SiteSetting>> GetAllRowsAsync() =>
        _context.SiteSettings.AsNoTracking().OrderBy(s => s.SortOrder).ToListAsync();

    public async Task SetAsync(string key, string value)
    {
        var row = await _context.SiteSettings.FirstOrDefaultAsync(s => s.Key == key);
        if (row == null)
        {
            _context.SiteSettings.Add(new SiteSetting { Key = key, Value = value });
        }
        else
        {
            row.Value = value;
        }
        if (_cache != null) _cache[key] = value;
    }

    public async Task SetManyAsync(Dictionary<string, string> values)
    {
        foreach (var pair in values) await SetAsync(pair.Key, pair.Value);
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
        await ResetCacheAsync();
    }

    public Task ResetCacheAsync()
    {
        _cache = null;
        return Task.CompletedTask;
    }
}
