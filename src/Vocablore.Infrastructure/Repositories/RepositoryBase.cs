using Microsoft.EntityFrameworkCore;
using Vocablore.Domain.Interfaces;
using Vocablore.Infrastructure.Persistence;

namespace Vocablore.Infrastructure.Repositories;

/// <summary>
/// Generic base repository. Concrete repos override specific methods as needed.
/// </summary>
public abstract class RepositoryBase<T> : IRepository<T> where T : class
{
    protected readonly ApplicationDbContext _db;

    protected RepositoryBase(ApplicationDbContext db)
    {
        _db = db;
    }

    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.Set<T>().FindAsync([id], ct);

    public virtual async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default) =>
        await _db.Set<T>().ToListAsync(ct);

    public virtual async Task AddAsync(T entity, CancellationToken ct = default) =>
        await _db.Set<T>().AddAsync(entity, ct);

    public virtual Task UpdateAsync(T entity, CancellationToken ct = default)
    {
        _db.Set<T>().Update(entity);
        return Task.CompletedTask;
    }

    public virtual Task DeleteAsync(T entity, CancellationToken ct = default)
    {
        _db.Set<T>().Remove(entity);
        return Task.CompletedTask;
    }
}
