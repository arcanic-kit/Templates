using Arcanic.FluentValidation;

namespace CleanArchitecture.WebApi.Endpoints.V1.Orders.Place;

public sealed class PlaceOrderRequestValidator : AbstractValidator<PlaceOrderRequest>
{
    public const int MaxLines = 50;

    public PlaceOrderRequestValidator()
    {
        RuleFor(static request => request.CustomerEmail).NotEmpty().EmailAddress().MaximumLength(320);

        RuleFor(static request => request.Lines)
            .NotEmpty()
            .Must(static lines => lines.Count <= MaxLines)
            .WithMessage($"An order can have at most {MaxLines} lines.")
            .Must(static lines => lines.DistinctBy(static line => line.ProductId).Count() == lines.Count)
            .WithMessage("A product can appear only once in an order.");

        // Each line has its own validator, applied to every element of the collection.
        RuleForEach(static request => request.Lines).SetValidator(new PlaceOrderLineRequestValidator());
    }
}

public sealed class PlaceOrderLineRequestValidator : AbstractValidator<PlaceOrderLineRequest>
{
    public PlaceOrderLineRequestValidator()
    {
        RuleFor(static line => line.ProductId).NotEmpty();
        RuleFor(static line => line.Quantity).InclusiveBetween(1, 1000);
    }
}
