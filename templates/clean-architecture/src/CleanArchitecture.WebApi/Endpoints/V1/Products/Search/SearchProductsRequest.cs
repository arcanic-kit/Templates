namespace CleanArchitecture.WebApi.Endpoints.V1.Products.Search;

/// <summary>Read from the query string: <c>GET /v1/products?name=key&amp;skip=0&amp;take=20</c>.</summary>
public sealed record SearchProductsRequest(string? Name, int? Skip, int? Take);
