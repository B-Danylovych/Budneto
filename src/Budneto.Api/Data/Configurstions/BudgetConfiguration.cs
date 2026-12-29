using Budneto.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Budneto.Api.Data.Configurstions;

public class BudgetConfiguration : IEntityTypeConfiguration<Budget>
{
    public void Configure(EntityTypeBuilder<Budget> builder)
    {
        builder.ToTable("budgets", t =>
        {
            t.HasCheckConstraint("budgets_name_min_length_check", "char_length(trim(name)) >= 2");
            t.HasCheckConstraint("budgets_planned_total_income_check", "planned_total_income >= (0)::numeric");
            t.HasCheckConstraint("budgets_planned_total_expense_check", "planned_total_expense >= (0)::numeric");
        });

        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id)
            .HasColumnName("id")
            .UseIdentityAlwaysColumn();

        builder.HasIndex(b => b.Name)
            .IsUnique();
        builder.Property(b => b.Name)
            .HasColumnName("name")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(b => b.PlannedTotalIncome)
            .HasColumnName("planned_total_income")
            .HasPrecision(19, 4)
            .HasDefaultValue(0m);

        builder.Property(b => b.PlannedTotalExpense)
            .HasColumnName("planned_total_expense")
            .HasPrecision(19, 4)
            .HasDefaultValue(0m);
    }
}
