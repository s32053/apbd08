using CodeFirst.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeFirst.Configurations;

public class ComponentConfiguration : IEntityTypeConfiguration<Component>
{
    public void Configure(EntityTypeBuilder<Component> builder)
    {
        builder.HasKey(e => e.Code);
        builder.Property(e => e.Code).HasMaxLength(10).IsFixedLength();
        builder.Property(e => e.Name).HasMaxLength(300).IsRequired();
        builder.Property(e => e.Description).HasColumnType("nvarchar(max)");

        builder.HasOne(e => e.ComponentManufacturer)
            .WithMany(m => m.Components)
            .HasForeignKey(e => e.ComponentManufacturersId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.ComponentType)
            .WithMany(t => t.Components)
            .HasForeignKey(e => e.ComponentTypesId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}