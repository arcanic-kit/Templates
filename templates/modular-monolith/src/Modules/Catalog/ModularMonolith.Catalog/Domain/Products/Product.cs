using Arcanic.Repository.Abstractions;
using Arcanic.Result;

namespace ModularMonolith.Catalog.Domain.Products;

/// <summary>A product of the catalog: an aggregate root, so it has a repository of its own.</summary>
internal sealed class Product : AggregateRoot<Guid>
{
    // For EF Core, which materializes stored products without running the rules of Create.
    private Product()
    {
    }

    private Product(Guid id, string name, string sku, decimal price) : base(id)
    {
        Name = name;
        Sku = sku;
        Price = price;
        IsActive = true;
    }

    public string Name { get; private set; } = string.Empty;

    /// <summary>The stock keeping unit: unique across the catalog, always upper case.</summary>
    public string Sku { get; private set; } = string.Empty;

    public decimal Price { get; private set; }

    /// <summary>Whether the product can still be ordered. A product is never deleted: orders keep pointing at it.</summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Creates an active product. The rules a request validator also checks (a name, a positive price) are checked
    /// again here: the domain never trusts its callers, and a rule broken here is a <see cref="Result"/> failure,
    /// not an exception.
    /// </summary>
    public static Result<Product> Create(string name, string sku, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return ProductErrors.NameRequired;
        }

        if (string.IsNullOrWhiteSpace(sku))
        {
            return ProductErrors.SkuRequired;
        }

        if (price <= 0)
        {
            return ProductErrors.InvalidPrice;
        }

        return new Product(Guid.NewGuid(), name.Trim(), NormalizeSku(sku), price);
    }

    /// <summary>The form a SKU is stored and compared in.</summary>
    public static string NormalizeSku(string sku) => sku.Trim().ToUpperInvariant();

    public Result ChangePrice(decimal price)
    {
        if (price <= 0)
        {
            return ProductErrors.InvalidPrice;
        }

        Price = price;
        return Result.Success();
    }

    public Result Deactivate()
    {
        if (!IsActive)
        {
            return ProductErrors.AlreadyInactive(Id);
        }

        IsActive = false;
        return Result.Success();
    }
}
