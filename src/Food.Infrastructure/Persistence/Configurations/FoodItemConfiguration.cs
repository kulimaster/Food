using Food.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food.Infrastructure.Persistence.Configurations;

public class FoodItemConfiguration : IEntityTypeConfiguration<FoodItem>
{
    public void Configure(EntityTypeBuilder<FoodItem> builder)
    {
        builder.ToTable("food_items");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(f => f.Kcal)
            .HasColumnType("numeric(10,2)");

        builder.Property(f => f.Proteins)
            .HasColumnType("numeric(10,2)");

        builder.Property(f => f.Carbs)
            .HasColumnType("numeric(10,2)");

        builder.Property(f => f.Fats)
            .HasColumnType("numeric(10,2)");

        builder.Property(f => f.Tags)
            .HasColumnType("text[]");
    }
}

