using ResinArt.Models;

namespace ResinArt.Repositories;

public interface IOrderRepository : IRepository<Order>
{
    Task<List<Order>> GetWithItemsAsync(OrderStatus? status = null, string? search = null);
    Task<Order?> GetWithItemsByIdAsync(int id);
    Task<Order?> GetByNumberAsync(string orderNumber);
    Task<string> GenerateOrderNumberAsync();
    Task<bool> ProductUsedInOrdersAsync(int productId);
}
