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
            t.HasCheckConstraint("budgets_period_start_first_day_check", "EXTRACT(DAY FROM period_start) = 1");
            t.HasCheckConstraint("budgets_total_planned_income_check", "total_planned_income >= (0)::numeric");
            t.HasCheckConstraint("budgets_total_planned_expense_check", "total_planned_expense >= (0)::numeric");
        });

        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id)
            .HasColumnName("id")
            .UseIdentityAlwaysColumn();

        builder.Property(b => b.Name)
            .HasColumnName("name")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(b => b.PeriodStart)
            .HasColumnName("period_start")
            .IsRequired();

        builder.Property(b => b.TotalPlannedIncome)
            .HasColumnName("total_planned_income")
            .HasPrecision(19, 4)
            .HasDefaultValue(0m)
            .IsRequired();

        builder.Property(b => b.TotalPlannedExpense)
            .HasColumnName("total_planned_expense")
            .HasPrecision(19, 4)
            .HasDefaultValue(0m)
            .IsRequired();
    }
}