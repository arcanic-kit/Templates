using Arcanic.FluentValidation;

namespace CleanArchitecture.WebApi.Endpoints.V1.Products.Create;

// Checks the request's shape before the endpoint runs. The business rules stay in the domain, which checks them
// again: a validator rejects malformed input early, it doesn't replace the domain's invariants.
public sealed class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductRequestValidator()
    {
        RuleFor(static request => request.Name).NotEmpty().MaximumLength(200);
        RuleFor(static request => request.Sku).NotEmpty().MaximumLength(50);
        RuleFor(static request => request.Price).GreaterThan(0);
    }
}
