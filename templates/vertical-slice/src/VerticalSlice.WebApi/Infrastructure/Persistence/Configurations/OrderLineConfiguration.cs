using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VerticalSlice.WebApi.Domain.Orders;

namespace VerticalSlice.WebApi.Infrastructure.Persistence.Configurations;

internal sealed class OrderLineConfiguration : IEntityTypeConfiguration<OrderLine>
{
    public void Configure(EntityTypeBuilder<OrderLine> builder)
    {
        builder.ToTable("order_lines");

        builder.HasKey(line => line.Id);
        builder.Property(line => line.Id).HasColumnName("id").ValueGeneratedNever();
        // Points at the product by id only: no foreign key to products, since the Product aggregate is separate and
        // the line keeps its own copy of the name and price.
        builder.Property(line => line.ProductId).HasColumnName("product_id").IsRequired();
        builder.Property(line => line.ProductName).HasColumnName("product_name").HasMaxLength(200).IsRequired();
        builder.Property(line => line.UnitPrice).HasColumnName("unit_price").IsRequired();
        builder.Property(line => line.Quantity).HasColumnName("quantity").IsRequired();

        builder.Ignore(line => line.LineTotal);
    }
}
