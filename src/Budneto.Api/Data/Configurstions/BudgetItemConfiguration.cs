using Budneto.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Budneto.Api.Data.Configurstions;

public class BudgetItemConfiguration : IEntityTypeConfiguration<BudgetItem>
{
    public void Configure(EntityTypeBuilder<BudgetItem> builder)
    {
        builder.ToTable("budget_items", t =>
        {
            t.HasCheckConstraint("budget_items_planned_amount_check", "planned_amount >= (0)::numeric");
        });

        builder.HasKey(bi => bi.Id);
        builder.Property(bi => bi.Id)
            .HasColumnName("id")
            .UseIdentityAlwaysColumn();

        builder.HasIndex(bi => new {bi.BudgetId, bi.CategoryId}, "budget_items_budget_id_category_id_idx")
            .IsUnique();

        builder.HasOne(bi => bi.Budget)
            .WithMany(b => b.BudgetItems)
            .HasForeignKey(bi => bi.BudgetId)
            .HasConstraintName("budget_items_budget_id_fkey")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        builder.Property(bi => bi.BudgetId)
            .HasColumnName("budget_id");

        builder.HasOne(bi => bi.Category)
            .WithMany(c => c.BudgetItems)
            .HasForeignKey(bi => bi.CategoryId)
            .HasConstraintName("budget_items_category_id_fkey")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        builder.Property(bi => bi.CategoryId)
            .HasColumnName("category_id");

        builder.Property(bi => bi.PlannedAmount)
            .HasColumnName("planned_amount")
            .HasPrecision(19, 4)
            .HasDefaultValue(0m)
            .IsRequired();
    }
}