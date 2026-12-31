using Budneto.Api.Entities;
using Budneto.Api.Entities.Enums;
using Budneto.Api.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Budneto.Api.Data.Configurstions;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("transactions");

        builder.HasKey(tr => tr.Id);
        builder.Property(tr => tr.Id)
            .HasColumnName("id")
            .UseIdentityAlwaysColumn();

        builder.HasIndex(cti => cti.SourceAccountId, "transactions_source_account_id_idx");
        builder.HasOne(tr => tr.SourceAccount)
            .WithMany(a => a.Transactions)
            .HasForeignKey(tr => tr.SourceAccountId)
            .HasConstraintName("transactions_source_account_id_fkey")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        builder.Property(tr => tr.SourceAccountId)
            .HasColumnName("source_account_id");

        builder.Property(tr => tr.FlowType)
            .HasColumnName("flow_type")
            .HasConversion<SnakeCaseStringEnumConverter<FlowType>>()
            .IsRequired();

        builder.Property(tr => tr.Description)
            .HasColumnName("description")
            .HasMaxLength(100);

        builder.Property(tr => tr.Note)
            .HasColumnName("note")
            .HasMaxLength(200);

        builder.HasIndex(tr => tr.OccurredAt, "transactions_occurred_at_idx");
        builder.Property(tr => tr.OccurredAt)
            .HasColumnName("occurred_at")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();
    }
}
