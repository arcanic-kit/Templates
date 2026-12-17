using Arcanic.FluentValidation;

namespace CleanArchitecture.WebApi.Endpoints.V1.Products.Search;

public sealed class SearchProductsRequestValidator : AbstractValidator<SearchProductsRequest>
{
    public SearchProductsRequestValidator()
    {
        RuleFor(static request => request.Name).MaximumLength(200);
        RuleFor(static request => request.Skip).GreaterThanOrEqualTo(0);
        RuleFor(static request => request.Take).InclusiveBetween(1, 100);
    }
}
