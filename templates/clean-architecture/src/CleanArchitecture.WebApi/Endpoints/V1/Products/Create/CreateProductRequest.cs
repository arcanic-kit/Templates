namespace CleanArchitecture.WebApi.Endpoints.V1.Products.Create;

/// <summary>Read from the JSON body: <c>POST /v1/products</c>.</summary>
public sealed record CreateProductRequest(string Name, string Sku, decimal Price);
