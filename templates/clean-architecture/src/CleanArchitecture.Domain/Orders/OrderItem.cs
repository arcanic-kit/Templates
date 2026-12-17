using CleanArchitecture.Domain.Products;

namespace CleanArchitecture.Domain.Orders;

/// <summary>What <see cref="Order.Place"/> is asked for: a product and how many of it.</summary>
public sealed record OrderItem(Product Product, int Quantity);
