using System.Linq.Expressions;

namespace DentalClinic.Domain.Interfaces;

/// <summary>
/// Generic repository contract providing CRUD operations and query support.
/// </summary>
public interface IGenericRepository<T> where T : class
{
    // ── Queries ───────────────────────────────────────────────────────────────
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

    /// <summary>Returns an IQueryable for advanced LINQ composition (no tracking).</summary>
    IQueryable<T> Query();

    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);

    // ── Commands ──────────────────────────────────────────────────────────────
    Task AddAsync(T entity);
    Task AddRangeAsync(IEnumerable<T> entities);
    void Update(T entity);
    void Remove(T entity);
    void RemoveRange(IEnumerable<T> entities);
}
