using Microsoft.EntityFrameworkCore;
using Vocablore.Domain.Entities;

namespace Vocablore.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Word> Words => Set<Word>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Apply all IEntityTypeConfiguration<T> in this assembly automatically
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Global soft-delete filters
        builder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);
        builder.Entity<Word>().HasQueryFilter(w => !w.IsDeleted);
    }
}
