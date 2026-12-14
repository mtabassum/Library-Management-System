using LibraryManagementSystem.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace LibraryManagementSystem.Infrastructure.Persistence.Configurations;

public sealed class BorrowRecordConfiguration : IEntityTypeConfiguration<BorrowRecord>
{
    public void Configure(EntityTypeBuilder<BorrowRecord> builder)
    {
        builder.HasOne<BookCopy>()
               .WithMany()
               .HasForeignKey(br => br.BookCopyId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Member>()
               .WithMany()
               .HasForeignKey(br => br.MemberId)
               .OnDelete(DeleteBehavior.Restrict);

        // SQL Server does not remember that a time is UTC. Say so when reading,
        // and the API sends these values with a "Z" on the end.
        var utc = new ValueConverter<DateTime, DateTime>(
            saved => saved,
            read => DateTime.SpecifyKind(read, DateTimeKind.Utc));

        builder.Property(br => br.IssueDate).HasConversion(utc);
        builder.Property(br => br.ReturnDate).HasConversion(utc);
    }
}

