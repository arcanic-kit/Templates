using Arcanic.FluentValidation;

namespace CleanArchitecture.WebApi.Endpoints.V1.Products.ChangePrice;

public sealed class ChangeProductPriceRequestValidator : AbstractValidator<ChangeProductPriceRequest>
{
    public ChangeProductPriceRequestValidator()
    {
        RuleFor(static request => request.Body.Price).GreaterThan(0);
    }
}
