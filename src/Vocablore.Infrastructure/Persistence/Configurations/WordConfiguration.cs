using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vocablore.Domain.Entities;

namespace Vocablore.Infrastructure.Persistence.Configurations;

public class WordConfiguration : IEntityTypeConfiguration<Word>
{
    public void Configure(EntityTypeBuilder<Word> builder)
    {
        builder.HasKey(w => w.Id);

        builder.Property(w => w.WordText)
               .IsRequired()
               .HasMaxLength(200)
               .HasColumnName("Word");

        builder.Property(w => w.Meaning)
               .IsRequired()
               .HasMaxLength(2000);

        builder.Property(w => w.Example)
               .HasMaxLength(2000);

        builder.Property(w => w.Weight)
               .HasDefaultValue(5);

        builder.Property(w => w.IsMastered)
               .HasDefaultValue(false);
    }
}
