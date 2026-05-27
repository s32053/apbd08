using CodeFirst.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeFirst.Configurations;

public class ComponentTypeConfiguration : IEntityTypeConfiguration<ComponentType>
{
    public void Configure(EntityTypeBuilder<ComponentType> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Abbreviation).HasMaxLength(30).IsRequired();
        builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
    }
}