namespace CleanArchitecture.WebApi.Endpoints.V1.Products.Search;

public sealed record SearchProductsResponse(Guid Id, string Name, string Sku, decimal Price, bool IsActive);
