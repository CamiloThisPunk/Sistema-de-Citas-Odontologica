using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using DentalClinic.Domain.Interfaces;
using DentalClinic.Infrastructure.Data;

namespace DentalClinic.Infrastructure.Repositories;

/// <summary>
/// Generic EF Core repository implementation.
/// SaveChanges is intentionally NOT called here — the Unit of Work owns persistence.
/// </summary>
public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly DentalDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(DentalDbContext context)
    {
        _context = context;
        _dbSet   = context.Set<T>();
    }

    // ── Queries ───────────────────────────────────────────────────────────────

    public async Task<T?> GetByIdAsync(int id)
        => await _dbSet.FindAsync(id);

    public async Task<IEnumerable<T>> GetAllAsync()
        => await _dbSet.AsNoTracking().ToListAsync();

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        => await _dbSet.AsNoTracking().Where(predicate).ToListAsync();

    /// <inheritdoc/>
    public IQueryable<T> Query()
        => _dbSet.AsNoTracking();

    public async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
        => await _dbSet.AnyAsync(predicate);

    public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
        => predicate is null
            ? await _dbSet.CountAsync()
            : await _dbSet.CountAsync(predicate);

    // ── Commands ──────────────────────────────────────────────────────────────

    public async Task AddAsync(T entity)
        => await _dbSet.AddAsync(entity);

    public async Task AddRangeAsync(IEnumerable<T> entities)
        => await _dbSet.AddRangeAsync(entities);

    public void Update(T entity)
        => _dbSet.Update(entity);

    public void Remove(T entity)
        => _dbSet.Remove(entity);

    public void RemoveRange(IEnumerable<T> entities)
        => _dbSet.RemoveRange(entities);
}
