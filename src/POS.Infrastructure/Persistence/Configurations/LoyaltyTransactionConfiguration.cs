using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;
using POS.Infrastructure.Common.Converters;
using POS.Shared.Enums;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class LoyaltyTransactionConfiguration : IEntityTypeConfiguration<LoyaltyTransaction>
{
    public void Configure(EntityTypeBuilder<LoyaltyTransaction> builder)
    {
        builder.ToTable("loyalty_transactions");

        builder.HasKey(lt => lt.Id);
        builder.Property(lt => lt.CreatedAt).HasDefaultValueSql("NOW()");

        builder.Property(lt => lt.Type)
            .HasConversion(new SnakeCaseEnumConverter<LoyaltyTxType>())
            .HasMaxLength(30)
            .IsRequired();

        builder.HasOne(lt => lt.Account)
            .WithMany(la => la.Transactions)
            .HasForeignKey(lt => lt.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(lt => lt.Order)
            .WithMany(o => o.LoyaltyTransactions)
            .HasForeignKey(lt => lt.OrderId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
