using Vocablore.Domain.Entities;

namespace Vocablore.Domain.Interfaces;

public interface IWordRepository : IRepository<Word>
{
    Task<IEnumerable<Word>> GetActiveWordsByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<IEnumerable<Word>> GetMasteredWordsByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<Word?> GetByIdAndUserIdAsync(Guid id, Guid userId, CancellationToken ct = default);
}
