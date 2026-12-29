using Budneto.Api.Entities;
using Budneto.Api.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Budneto.Api.Data.Configurstions;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("categories", t =>
        {
            t.HasCheckConstraint("categories_type_check", "type IN ('income', 'expense')");
            t.HasCheckConstraint("categories_name_min_length_check", "char_length(trim(name)) >= 2");
        });

        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id)
            .HasColumnName("id")
            .UseIdentityAlwaysColumn();

        builder.HasIndex(c => new { c.Type, c.Name })
            .IsUnique();

        builder.Property(c => c.Type)
            .HasColumnName("type")
            .HasConversion<string>
                (v => v == FlowType.Income ? "income" : "expense",
                 v => v == "income" ? FlowType.Income : FlowType.Expense)
            .IsRequired();

        builder.Property(c => c.Name)
            .HasColumnName("name")
            .HasMaxLength(50)
            .IsRequired();
    }
}

    //public int Id { get; set; }
    //public required CategoryType Type { get; set; }
    //public required string Name { get; set; }
    //public ICollection<BudgetItem> Items { get; set; } = new List<BudgetItem>();