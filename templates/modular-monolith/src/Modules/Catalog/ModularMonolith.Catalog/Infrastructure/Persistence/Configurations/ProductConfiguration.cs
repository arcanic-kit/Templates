using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModularMonolith.Catalog.Domain.Products;

namespace ModularMonolith.Catalog.Infrastructure.Persistence.Configurations;

// Table and column names are explicit, so renaming or moving a class never changes the schema by accident.
internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("catalog_products");

        builder.HasKey(product => product.Id);
        builder.Property(product => product.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(product => product.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        builder.Property(product => product.Sku).HasColumnName("sku").HasMaxLength(50).IsRequired();
        // SQLite has no decimal type: EF Core stores it as TEXT, which keeps the exact value.
        builder.Property(product => product.Price).HasColumnName("price").IsRequired();
        builder.Property(product => product.IsActive).HasColumnName("is_active").IsRequired();

        builder.HasIndex(product => product.Sku).IsUnique();
    }
}
