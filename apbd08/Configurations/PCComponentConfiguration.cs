using CodeFirst.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeFirst.Configurations;

public class PCComponentConfiguration : IEntityTypeConfiguration<PCComponent>
{
    public void Configure(EntityTypeBuilder<PCComponent> builder)
    {
        builder.HasKey(e => new { e.PCId, e.ComponentCode });

        builder.Property(e => e.ComponentCode).HasMaxLength(10).IsFixedLength();
        builder.Property(e => e.Amount).IsRequired();

        builder.HasOne(e => e.PC)
            .WithMany(p => p.PCComponents)
            .HasForeignKey(e => e.PCId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Component)
            .WithMany(c => c.PCComponents)
            .HasForeignKey(e => e.ComponentCode)
            .OnDelete(DeleteBehavior.Restrict);
    }
}