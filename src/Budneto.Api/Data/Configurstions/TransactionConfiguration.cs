using Budneto.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Budneto.Api.Data.Configurstions;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("transactions", t =>
        {

        });

        builder.HasKey(tr => tr.Id);
        builder.Property(tr => tr.Id)
            .HasColumnName("id")
            .UseIdentityAlwaysColumn();

        builder.HasOne(tr => tr.SourceAccount)
            .WithMany(a => a.Transactions)
            .HasForeignKey(tr => tr.SourceAccountId)
            .HasConstraintName("transactions_source_account_id_fkey")
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        builder.Property(tr => tr.SourceAccountId)
            .HasColumnName("source_account_id");

        builder.Property(tr => tr.Description)
            .HasColumnName("description")
            .HasMaxLength(100);

        builder.Property(tr => tr.Note)
            .HasColumnName("note")
            .HasMaxLength(200);

        builder.Property(tr => tr.OccurredAt)
            .HasColumnName("occurred_at")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();
    }
}
