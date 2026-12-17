namespace CleanArchitecture.Application.UnitTests.Support;

/// <summary>A <see cref="TimeProvider"/> stopped at a known time, for handlers that read the clock.</summary>
internal static class Clock
{
    public static readonly DateTimeOffset Now = new(2026, 1, 15, 10, 0, 0, TimeSpan.Zero);

    public static TimeProvider At(DateTimeOffset now)
    {
        var timeProvider = Substitute.For<TimeProvider>();
        timeProvider.GetUtcNow().Returns(now);

        return timeProvider;
    }
}
