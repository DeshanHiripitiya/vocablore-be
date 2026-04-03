using Microsoft.EntityFrameworkCore;
using Vocablore.Domain.Entities;
using Vocablore.Domain.Interfaces;
using Vocablore.Infrastructure.Persistence;

namespace Vocablore.Infrastructure.Repositories;

public class WordRepository : RepositoryBase<Word>, IWordRepository
{
    public WordRepository(ApplicationDbContext db) : base(db) { }

    public async Task<IEnumerable<Word>> GetActiveWordsByUserIdAsync(Guid userId, CancellationToken ct = default) =>
        await _db.Words
                 .Where(w => w.UserId == userId && !w.IsMastered && !w.IsDeleted)
                 .OrderByDescending(w => w.CreatedAt)
                 .ToListAsync(ct);

    public async Task<IEnumerable<Word>> GetMasteredWordsByUserIdAsync(Guid userId, CancellationToken ct = default) =>
        await _db.Words
                 .Where(w => w.UserId == userId && w.IsMastered && !w.IsDeleted)
                 .OrderByDescending(w => w.UpdatedAt)
                 .ToListAsync(ct);

    public async Task<Word?> GetByIdAndUserIdAsync(Guid id, Guid userId, CancellationToken ct = default) =>
        await _db.Words.FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId && !w.IsDeleted, ct);
}
