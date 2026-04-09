using Microsoft.EntityFrameworkCore;
using MyApi.Domain.Entities;
using MyApi.Domain.ValueObjects;

namespace MyApi.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Description).HasMaxLength(1000);

            // Value Object: ProductName como owned type
            entity.OwnsOne(e => e.Name, b =>
                b.Property(n => n.Value).IsRequired().HasMaxLength(ProductName.MaxLength));

            // Value Object: Money como owned type
            entity.OwnsOne(e => e.Price, b =>
            {
                b.Property(p => p.Amount).HasPrecision(18, 2);
                b.Property(p => p.Currency).HasMaxLength(3);
            });

            // Value Object: Stock como owned type
            entity.OwnsOne(e => e.Stock, b =>
                b.Property(s => s.Quantity));

            // Domain Events não são persistidos
            entity.Ignore(e => e.DomainEvents);
        });
    }
}
