using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ResinArt.Data;

namespace ResinArt.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly ApplicationDbContext Context;
    protected readonly DbSet<T> DbSet;

    public Repository(ApplicationDbContext context)
    {
        Context = context;
        DbSet = context.Set<T>();
    }

    public Task<List<T>> GetAllAsync() => DbSet.AsNoTracking().ToListAsync();
    public Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate) => DbSet.Where(predicate).ToListAsync();
    public Task<T?> GetByIdAsync(int id) => DbSet.FindAsync(id).AsTask();
    public Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate) => DbSet.FirstOrDefaultAsync(predicate);
    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate) => DbSet.AnyAsync(predicate);
    public Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null) => predicate == null ? DbSet.CountAsync() : DbSet.CountAsync(predicate);
    public Task AddAsync(T entity) => DbSet.AddAsync(entity).AsTask();
    public void Update(T entity) => DbSet.Update(entity);
    public void Remove(T entity) => DbSet.Remove(entity);
    public Task<int> SaveChangesAsync() => Context.SaveChangesAsync();
    public IQueryable<T> Query() => DbSet.AsQueryable();
}
