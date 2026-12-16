using Microsoft.EntityFrameworkCore;
using ResinArt.Data;
using ResinArt.Models;

namespace ResinArt.Repositories;

public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(ApplicationDbContext context) : base(context) { }

    public async Task<List<Order>> GetWithItemsAsync(OrderStatus? status = null, string? search = null)
    {
        var query = DbSet.Include(o => o.Items).AsQueryable();
        if (status.HasValue) query = query.Where(o => o.Status == status.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(o => o.OrderNumber.Contains(term) || o.CustomerName.Contains(term) || o.Phone.Contains(term));
        }
        return await query.OrderByDescending(o => o.CreatedAt).ToListAsync();
    }

    public Task<Order?> GetWithItemsByIdAsync(int id) =>
        DbSet.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);

    public Task<Order?> GetByNumberAsync(string orderNumber) =>
        DbSet.Include(o => o.Items).FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);

    public async Task<string> GenerateOrderNumberAsync()
    {
        var stamp = DateTime.UtcNow.ToString("yyMMdd");
        var todayCount = await DbSet.CountAsync(o => o.OrderNumber.StartsWith($"RA-{stamp}"));
        return $"RA-{stamp}-{todayCount + 1:D3}";
    }

    public Task<bool> ProductUsedInOrdersAsync(int productId) => Context.OrderItems.AnyAsync(i => i.ProductId == productId);
}
