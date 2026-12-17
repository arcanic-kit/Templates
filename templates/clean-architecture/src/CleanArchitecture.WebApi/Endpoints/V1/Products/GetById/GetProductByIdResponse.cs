namespace CleanArchitecture.WebApi.Endpoints.V1.Products.GetById;

public sealed record GetProductByIdResponse(Guid Id, string Name, string Sku, decimal Price, bool IsActive);
