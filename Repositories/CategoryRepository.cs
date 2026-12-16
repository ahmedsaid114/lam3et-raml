using Microsoft.EntityFrameworkCore;
using ResinArt.Data;
using ResinArt.Models;

namespace ResinArt.Repositories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(ApplicationDbContext context) : base(context) { }

    public Task<List<Category>> GetActiveWithProductsAsync() => DbSet
        .Include(c => c.Products.Where(p => p.IsPublished))
        .ThenInclude(p => p.Images)
        .Where(c => c.IsActive)
        .OrderBy(c => c.SortOrder)
        .ToListAsync();

    public Task<Category?> GetWithProductsAsync(int id) => DbSet
        .Include(c => c.Products).ThenInclude(p => p.Images)
        .FirstOrDefaultAsync(c => c.Id == id);

    public Task<Category?> GetBySlugAsync(string slug) => DbSet.FirstOrDefaultAsync(c => c.Slug == slug);

    public Task<bool> SlugExistsAsync(string slug, int? exceptId = null) =>
        DbSet.AnyAsync(c => c.Slug == slug && (!exceptId.HasValue || c.Id != exceptId.Value));

    public Task<bool> HasProductsAsync(int categoryId) => Context.Products.AnyAsync(p => p.CategoryId == categoryId);
}
