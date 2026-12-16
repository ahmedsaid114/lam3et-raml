using Microsoft.EntityFrameworkCore;
using ResinArt.Data;
using ResinArt.Models;

namespace ResinArt.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context) : base(context) { }

    private IQueryable<Product> WithDetails() => DbSet
        .Include(p => p.Category)
        .Include(p => p.Images)
        .Include(p => p.Sizes)
        .Include(p => p.ColorOptions);

    public async Task<List<Product>> GetPublishedWithDetailsAsync(int? categoryId = null, string? search = null, string? sort = null, bool? featured = null)
    {
        var query = WithDetails().Where(p => p.IsPublished);
        if (categoryId.HasValue) query = query.Where(p => p.CategoryId == categoryId.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.Name.Contains(term) || p.ShortDescription.Contains(term) || (p.Description != null && p.Description.Contains(term)));
        }
        if (featured.HasValue) query = query.Where(p => p.IsFeatured == featured.Value);

        query = sort switch
        {
            "price-asc" => query.OrderBy(p => p.BasePrice),
            "price-desc" => query.OrderByDescending(p => p.BasePrice),
            "newest" => query.OrderByDescending(p => p.CreatedAt),
            _ => query.OrderBy(p => p.SortOrder).ThenByDescending(p => p.CreatedAt)
        };
        return await query.ToListAsync();
    }

    public Task<Product?> GetWithDetailsAsync(int id) => WithDetails().FirstOrDefaultAsync(p => p.Id == id);

    public Task<Product?> GetPublishedBySlugAsync(string slug) => WithDetails().FirstOrDefaultAsync(p => p.Slug == slug && p.IsPublished);

    public async Task<List<Product>> GetFeaturedAsync(int take = 6) =>
        await WithDetails().Where(p => p.IsPublished && p.IsFeatured).OrderBy(p => p.SortOrder).Take(take).ToListAsync();

    public async Task<List<Product>> GetRelatedAsync(Product product, int take = 4) =>
        await WithDetails().Where(p => p.IsPublished && p.CategoryId == product.CategoryId && p.Id != product.Id)
            .OrderBy(p => p.SortOrder).Take(take).ToListAsync();

    public async Task<List<Product>> GetLatestAsync(int take = 8) =>
        await WithDetails().Where(p => p.IsPublished).OrderByDescending(p => p.CreatedAt).Take(take).ToListAsync();

    public Task<bool> SlugExistsAsync(string slug, int? exceptId = null) =>
        DbSet.AnyAsync(p => p.Slug == slug && (!exceptId.HasValue || p.Id != exceptId.Value));

    public Task<List<Product>> GetAllWithDetailsAsync() =>
        WithDetails().OrderBy(p => p.SortOrder).ThenByDescending(p => p.CreatedAt).ToListAsync();
}
