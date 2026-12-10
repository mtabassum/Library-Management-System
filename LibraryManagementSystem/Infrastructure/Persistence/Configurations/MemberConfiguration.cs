using LibraryManagementSystem.Domain;
using LibraryManagementSystem.Features.Members;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Infrastructure.Persistence.Configurations;
    public sealed class MemberConfiguration : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(m => m.MemberCode)
                   .HasMaxLength(8)
                   .IsRequired();

            builder.HasIndex(m => m.MemberCode).IsUnique();


            builder.Property(m => m.Name).HasMaxLength(MemberLimits.NameMaxLength).IsRequired();
            builder.Property(m => m.Phone).HasMaxLength(PhoneNumber.Length).IsRequired();
            builder.Property(m => m.Address).HasMaxLength(MemberLimits.AddressMaxLength).IsRequired();
    }
    }

