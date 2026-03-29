using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.ToTable("sessions");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Token).HasColumnType("text").IsRequired();
        builder.HasIndex(s => s.Token).IsUnique();
        builder.Property(s => s.FailedAttempts).HasDefaultValue((short)0);
        builder.Property(s => s.CreatedAt).HasDefaultValueSql("NOW()");

        builder.HasOne(s => s.Counter)
            .WithMany(c => c.Sessions)
            .HasForeignKey(s => s.CounterId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
