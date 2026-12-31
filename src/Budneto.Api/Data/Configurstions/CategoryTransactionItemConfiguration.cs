using Budneto.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Budneto.Api.Data.Configurstions;

public class CategoryTransactionItemConfiguration : IEntityTypeConfiguration<CategoryTransactionItem>
{
    public void Configure(EntityTypeBuilder<CategoryTransactionItem> builder)
    {
        builder.ToTable("category_transaction_items");

        builder.HasKey(cti => cti.Id);
        builder.Property(cti => cti.Id)
            .HasColumnName("id")
            .UseIdentityAlwaysColumn();

        builder.HasIndex(cti => cti.TransactionId, "category_transaction_items_transaction_id_idx");
        builder.HasOne(cti => cti.Transaction)
            .WithMany(t => t.CategoryTransactionItems)
            .HasForeignKey(cti => cti.TransactionId)
            .HasConstraintName("category_transaction_items_transaction_id_fkey")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        builder.Property(cti => cti.TransactionId)
            .HasColumnName("transaction_id");

        builder.HasIndex(cti => cti.CategoryId, "category_transaction_items_category_id_idx");
        builder.HasOne(cti => cti.Category)
            .WithMany(c => c.CategoryTransactionItems)
            .HasForeignKey(cti => cti.CategoryId)
            .HasConstraintName("category_transaction_items_category_id_fkey")
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        builder.Property(cti => cti.CategoryId)
            .HasColumnName("category_id");

        builder.HasIndex(cti => cti.BudgetId, "category_transaction_items_budget_id_idx");
        builder.HasOne(cti => cti.Budget)
            .WithMany(b => b.CategoryTransactionItems)
            .HasForeignKey(cti => cti.BudgetId)
            .HasConstraintName("category_transaction_items_budget_id_fkey")
            .OnDelete(DeleteBehavior.SetNull);
        builder.Property(cti => cti.BudgetId)
            .HasColumnName("budget_id");

        builder.Property(cti => cti.Amount)
            .HasColumnName("amount")
            .HasPrecision(19, 4)
            .IsRequired();
    }
}