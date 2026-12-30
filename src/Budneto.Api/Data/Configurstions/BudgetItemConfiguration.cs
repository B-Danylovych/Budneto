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
            t.HasCheckConstraint("budget_items_amount_check", "planned_amount >= (0)::numeric");
        });

        builder.HasIndex(i => new {i.BudgetId, i.CategoryId}, "budget_items_budget_id_category_id_idx")
            .IsUnique();

        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id)
            .HasColumnName("id")
            .UseIdentityAlwaysColumn();

        builder.HasOne(i => i.Budget)
            .WithMany(b => b.Items)
            .HasForeignKey(i => i.BudgetId)
            .HasConstraintName("budget_items_budget_id_fkey")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        builder.Property(i => i.BudgetId)
            .HasColumnName("budget_id");

        builder.HasOne(i => i.Category)
            .WithMany(c => c.BudgetItems)
            .HasForeignKey(i => i.CategoryId)
            .HasConstraintName("budget_items_category_id_fkey")
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        builder.Property(i => i.CategoryId)
            .HasColumnName("category_id");

        builder.Property(i => i.PlannedAmount)
            .HasColumnName("planned_amount")
            .HasPrecision(19, 4)
            .HasDefaultValue(0m)
            .IsRequired();
    }
}