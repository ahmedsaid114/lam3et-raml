using ResinArt.Models;

namespace ResinArt.Repositories;

public interface ICategoryRepository : IRepository<Category>
{
    Task<List<Category>> GetActiveWithProductsAsync();
    Task<Category?> GetWithProductsAsync(int id);
    Task<Category?> GetBySlugAsync(string slug);
    Task<bool> SlugExistsAsync(string slug, int? exceptId = null);
    Task<bool> HasProductsAsync(int categoryId);
}
