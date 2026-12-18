using Arcanic.Result;

namespace ModularMonolith.Catalog.Domain.Products;

/// <summary>
/// The product's expected failures. Each <see cref="ErrorType"/> becomes an HTTP status in the API
/// (Validation 400, NotFound 404, Conflict 409), so the domain never refers to HTTP itself.
/// </summary>
internal static class ProductErrors
{
    public static readonly Error NameRequired = Error.Validation("Product.NameRequired", "A product needs a name.");

    public static readonly Error SkuRequired = Error.Validation("Product.SkuRequired", "A product needs a SKU.");

    public static readonly Error InvalidPrice = Error.Validation("Product.InvalidPrice", "The price must be greater than zero.");

    public static Error NotFound(Guid id) => Error.NotFound("Product.NotFound", $"Product {id} was not found.");

    public static Error DuplicateSku(string sku) => Error.Conflict("Product.DuplicateSku", $"A product with SKU '{sku}' already exists.");

    public static Error AlreadyInactive(Guid id) => Error.Conflict("Product.AlreadyInactive", $"Product {id} is already inactive.");
}
