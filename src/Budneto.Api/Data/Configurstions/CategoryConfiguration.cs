using Budneto.Api.Entities;
using Budneto.Api.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.ComponentModel;

namespace Budneto.Api.Data.Configurstions;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    private const string IncomeValue = "income";
    private const string ExpenseValue = "expense";

    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("categories", t =>
        {
            t.HasCheckConstraint("categories_type_check", $"flow_type IN ('{IncomeValue}', '{ExpenseValue}')");
            t.HasCheckConstraint("categories_name_min_length_check", "char_length(trim(name)) >= 2");
        });

        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id)
            .HasColumnName("id")
            .UseIdentityAlwaysColumn();

        builder.HasIndex(c => new { c.FlowType, c.Name }, "categories_flow_type_name_idx")
            .IsUnique();

        builder.Property(c => c.FlowType)
            .HasColumnName("flow_type")
            .HasConversion<string>(
                ft => ToProvider(ft),
                ft => FromProvider(ft))
            .IsRequired();

        builder.Property(c => c.Name)
            .HasColumnName("name")
            .HasMaxLength(50)
            .IsRequired();
    }

    private static string ToProvider(FlowType ft) => ft switch
    {
        FlowType.Income => IncomeValue,
        FlowType.Expense => ExpenseValue,
        _ => throw new InvalidEnumArgumentException("ef core FlowType value is invalid")
    };

    private static FlowType FromProvider(string ft) => ft switch
    {
        IncomeValue => FlowType.Income,
        ExpenseValue => FlowType.Expense,
        _ => throw new ArgumentException("db flow_type value is invalid")
    };
}