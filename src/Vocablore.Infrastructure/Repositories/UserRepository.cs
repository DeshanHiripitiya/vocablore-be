using Microsoft.EntityFrameworkCore;
using Vocablore.Domain.Entities;
using Vocablore.Domain.Interfaces;
using Vocablore.Infrastructure.Persistence;

namespace Vocablore.Infrastructure.Repositories;

public class UserRepository : RepositoryBase<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext db) : base(db) { }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        await _db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);
}
