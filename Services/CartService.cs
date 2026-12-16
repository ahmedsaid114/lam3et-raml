using System.Text.Json;

namespace ResinArt.Services;

public class CartService : ICartService
{
    private const string SessionKey = "sabba.cart";
    private readonly IHttpContextAccessor _http;
    private List<CartLine>? _lines;

    public CartService(IHttpContextAccessor http) => _http = http;

    private ISession Session => _http.HttpContext!.Session;

    public List<CartLine> GetLines()
    {
        if (_lines != null) return _lines;
        var raw = Session.GetString(SessionKey);
        _lines = string.IsNullOrEmpty(raw) ? new List<CartLine>() : JsonSerializer.Deserialize<List<CartLine>>(raw) ?? new List<CartLine>();
        return _lines;
    }

    private void Persist() => Session.SetString(SessionKey, JsonSerializer.Serialize(GetLines()));

    public int Count => GetLines().Sum(l => l.Quantity);
    public decimal Subtotal => GetLines().Sum(l => l.LineTotal);

    public void Add(CartLine line)
    {
        var lines = GetLines();
        var existing = lines.FirstOrDefault(l => l.Key == line.Key);
        if (existing != null) existing.Quantity += line.Quantity;
        else lines.Add(line);
        Persist();
    }

    public void UpdateQuantity(string key, int quantity)
    {
        var lines = GetLines();
        var line = lines.FirstOrDefault(l => l.Key == key);
        if (line == null) return;
        if (quantity <= 0) lines.Remove(line);
        else line.Quantity = Math.Min(quantity, 20);
        Persist();
    }

    public void Remove(string key)
    {
        var lines = GetLines();
        lines.RemoveAll(l => l.Key == key);
        Persist();
    }

    public void Clear()
    {
        _lines = new List<CartLine>();
        Persist();
    }
}
