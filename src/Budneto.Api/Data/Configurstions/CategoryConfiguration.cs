using Budneto.Api.Entities;
using Budneto.Api.Entities.Enums;
using Budneto.Api.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.ComponentModel;

namespace Budneto.Api.Data.Configurstions;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("categories", t =>
        {
            t.HasCheckConstraint("categories_type_check", $"flow_type IN ('income', 'expense')");
            t.HasCheckConstraint("categories_name_min_length_check", "char_length(trim(name)) >= 2");
        });

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id)
            .HasColumnName("id")
            .UseIdentityAlwaysColumn();

        builder.HasIndex(c => new { c.FlowType, c.Name }, "categories_flow_type_name_idx")
            .IsUnique();

        builder.Property(c => c.FlowType)
            .HasColumnName("flow_type")
            .HasConversion<SnakeCaseStringEnumConverter<FlowType>>()
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Throw);
        // db immutability is not configured yet. You can use before update function for this purpose

        builder.Property(c => c.Name)
            .HasColumnName("name")
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(c => c.SystemCategoryType, "categories_system_category_type_idx");
        builder.Property(c => c.SystemCategoryType)
            .HasColumnName("system_category_type")
            .HasConversion<SnakeCaseStringEnumConverter<SystemCategoryType>>()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Throw);
        // db immutability is not configured yet. You can use before update function for this purpose
    }
}