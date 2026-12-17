using CleanArchitecture.Application.Common.Email;
using CleanArchitecture.Application.Events.Orders.OrderPlaced;
using Microsoft.Extensions.Logging.Abstractions;

namespace CleanArchitecture.Application.UnitTests.Events.Orders.OrderPlaced;

/// <summary>Sending the confirmation email of a placed order.</summary>
public sealed class SendConfirmationEmailHandlerTests
{
    private static readonly OrderPlacedEvent Event = new(Guid.NewGuid(), "ada@example.com", 139.70m);

    private readonly IEmailSender _emailSender = Substitute.For<IEmailSender>();
    private readonly SendConfirmationEmailHandler _handler;

    public SendConfirmationEmailHandlerTests() =>
        _handler = new SendConfirmationEmailHandler(_emailSender, NullLogger<SendConfirmationEmailHandler>.Instance);

    /// <summary>The customer gets an email naming their order and its total.</summary>
    [Fact]
    public async Task OrderPlaced_SendsEmailToCustomer()
    {
        // Act
        await _handler.HandleAsync(Event, CancellationToken.None);

        // Assert
        await _emailSender.Received(1).SendAsync(
            Arg.Is<EmailMessage>(email =>
                email.To == "ada@example.com"
                && email.Subject.Contains(Event.OrderId.ToString())
                && email.Body.Contains("139.70")),
            Arg.Any<CancellationToken>());
    }

    /// <summary>A failed email is logged, not thrown: the order stands and the other handlers still run.</summary>
    [Fact]
    public async Task EmailFails_DoesNotThrow()
    {
        // Arrange
        _emailSender.SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new InvalidOperationException("The email provider is down.")));

        // Act
        var exception = await Record.ExceptionAsync(() => _handler.HandleAsync(Event, CancellationToken.None));

        // Assert
        Assert.Null(exception);
    }
}
