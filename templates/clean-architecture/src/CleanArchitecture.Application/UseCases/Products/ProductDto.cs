using CleanArchitecture.Domain.Products;

namespace CleanArchitecture.Application.UseCases.Products;

/// <summary>
/// A product as the use cases return it. Handlers never return entities: the API maps DTOs to its own responses,
/// so the domain can change without changing the HTTP contract.
/// </summary>
public sealed record ProductDto(Guid Id, string Name, string Sku, decimal Price, bool IsActive)
{
    public static ProductDto From(Product product) =>
        new(product.Id, product.Name, product.Sku, product.Price, product.IsActive);
}
