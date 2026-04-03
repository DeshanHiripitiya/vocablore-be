using Vocablore.Domain.Interfaces;
using Vocablore.Infrastructure.Persistence;
using Vocablore.Infrastructure.Repositories;

namespace Vocablore.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _db;

    public IUserRepository Users { get; }
    public IWordRepository Words { get; }

    public UnitOfWork(ApplicationDbContext db)
    {
        _db = db;
        Users = new UserRepository(db);
        Words = new WordRepository(db);
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        await _db.SaveChangesAsync(ct);

    public void Dispose() => _db.Dispose();
}
