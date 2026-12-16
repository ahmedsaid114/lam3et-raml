using ResinArt.Models;

namespace ResinArt.Repositories;

public interface IProductRepository : IRepository<Product>
{
    Task<List<Product>> GetPublishedWithDetailsAsync(int? categoryId = null, string? search = null, string? sort = null, bool? featured = null);
    Task<Product?> GetWithDetailsAsync(int id);
    Task<Product?> GetPublishedBySlugAsync(string slug);
    Task<List<Product>> GetFeaturedAsync(int take = 6);
    Task<List<Product>> GetRelatedAsync(Product product, int take = 4);
    Task<List<Product>> GetLatestAsync(int take = 8);
    Task<bool> SlugExistsAsync(string slug, int? exceptId = null);
    Task<List<Product>> GetAllWithDetailsAsync();
}
