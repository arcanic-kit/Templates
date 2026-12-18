using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModularMonolith.Ordering.Domain.Orders;

namespace ModularMonolith.Ordering.Infrastructure.Persistence.Configurations;

internal sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("ordering_orders");

        builder.HasKey(order => order.Id);
        builder.Property(order => order.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(order => order.CustomerEmail).HasColumnName("customer_email").HasMaxLength(320).IsRequired();
        builder.Property(order => order.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(order => order.PlacedAtUtc).HasColumnName("placed_at_utc").IsRequired();
        builder.Property(order => order.CancelledAtUtc).HasColumnName("cancelled_at_utc");

        // Computed by the domain from the lines, never stored.
        builder.Ignore(order => order.Total);

        // The lines belong to the order: a required relationship, so deleting an order deletes its lines. The
        // foreign key is a shadow property: the domain's OrderLine doesn't need to know its order's id.
        builder.HasMany(order => order.Lines)
            .WithOne()
            .HasForeignKey("order_id")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        // EF Core fills the private _lines field behind the read-only Lines collection.
        builder.Navigation(order => order.Lines).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
