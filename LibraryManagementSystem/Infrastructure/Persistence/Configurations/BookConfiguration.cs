using LibraryManagementSystem.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Infrastructure.Persistence.Configurations;

public sealed class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.Property(b => b.Title).HasMaxLength(300).IsRequired();
        builder.Property(b => b.Author).HasMaxLength(200).IsRequired();
        builder.Property(b => b.Isbn).HasMaxLength(13).IsRequired();   // stored without dashes
        builder.Property(b => b.Category).HasMaxLength(100).IsRequired();
        builder.Property(b => b.Publisher).HasMaxLength(200).IsRequired();

        builder.HasIndex(b => b.Isbn).IsUnique();
    }
}
