using CodeFirst.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodeFirst.Data;

public class AppDbContext : DbContext
{
    protected AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<PC> PCs { get; set; } = null!;
    public DbSet<Component> Components { get; set; } = null!;
    public DbSet<PCComponent> PCComponents { get; set; } = null!;
    public DbSet<ComponentType> ComponentTypes { get; set; } = null!;
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ComponentType>().HasData(
        new ComponentType
        {
            Id = 1,
            Abbreviation = "CPU",
            Name = "Processor"
        },
        new ComponentType
        {
            Id = 2,
            Abbreviation = "GPU",
            Name = "Graphics Card"
        },
        new ComponentType
        {
            Id = 3,
            Abbreviation = "RAM",
            Name = "Memory"
        }
    );

    modelBuilder.Entity<ComponentManufacturer>().HasData(
        new ComponentManufacturer
        {
            Id = 1,
            Abbreviation = "INT",
            FullName = "Intel Corporation",
            FoundationDate = new DateTime(1968, 7, 18)
        },
        new ComponentManufacturer
        {
            Id = 2,
            Abbreviation = "AMD",
            FullName = "Advanced Micro Devices",
            FoundationDate = new DateTime(1969, 5, 1)
        },
        new ComponentManufacturer
        {
            Id = 3,
            Abbreviation = "CRS",
            FullName = "Corsair",
            FoundationDate = new DateTime(1994, 1, 1)
        }
    );

    modelBuilder.Entity<Component>().HasData(
        new Component
        {
            Code = "CPU001",
            Name = "Intel Core i7-12700K",
            Description = "12-Core Processor",
            ComponentManufacturersId = 1,
            ComponentTypesId = 1
        },
        new Component
        {
            Code = "GPU001",
            Name = "AMD Radeon RX 7800 XT",
            Description = "Gaming Graphics Card",
            ComponentManufacturersId = 2,
            ComponentTypesId = 2
        },
        new Component
        {
            Code = "RAM001",
            Name = "Corsair Vengeance 32GB",
            Description = "DDR5 Memory Kit",
            ComponentManufacturersId = 3,
            ComponentTypesId = 3
        }
    );

    modelBuilder.Entity<PC>().HasData(
        new PC
        {
            Id = 1,
            Name = "Gaming Beast",
            Weight = 12.5f,
            Warranty = 36,
            CreatedAt = new DateTime(2025, 1, 10),
            Stock = 5
        },
        new PC
        {
            Id = 2,
            Name = "Office Pro",
            Weight = 8.2f,
            Warranty = 24,
            CreatedAt = new DateTime(2025, 1, 15),
            Stock = 10
        },
        new PC
        {
            Id = 3,
            Name = "Creator Studio",
            Weight = 10.1f,
            Warranty = 48,
            CreatedAt = new DateTime(2025, 1, 20),
            Stock = 3
        }
    );

    modelBuilder.Entity<PCComponent>().HasData(
        new PCComponent
        {
            PCId = 1,
            ComponentCode = "CPU001",
            Amount = 1
        },
        new PCComponent
        {
            PCId = 1,
            ComponentCode = "GPU001",
            Amount = 1
        },
        new PCComponent
        {
            PCId = 1,
            ComponentCode = "RAM001",
            Amount = 2
        }
    );
    }
}