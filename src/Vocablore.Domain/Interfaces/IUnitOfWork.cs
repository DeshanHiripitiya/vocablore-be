namespace Vocablore.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    IWordRepository Words { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
