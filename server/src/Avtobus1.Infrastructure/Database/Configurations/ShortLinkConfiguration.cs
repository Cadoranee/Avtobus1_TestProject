using Avtobus1.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Avtobus1.Infrastructure.Database.Configurations;

public sealed class ShortLinkConfiguration : IEntityTypeConfiguration<ShortLink>
{
    public void Configure(EntityTypeBuilder<ShortLink> builder)
    {
        builder.ToTable("ShortLinks");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.LongUrl).IsRequired().HasMaxLength(2048);
        builder.Property(x => x.ShortCode).IsRequired().HasMaxLength(32);
        builder.HasIndex(x => x.ShortCode).IsUnique();
    }
}
