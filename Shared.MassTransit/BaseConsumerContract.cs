namespace Shared.MassTransit;

public abstract record BaseConsumerContract
{
    public string EventId { get; init; } = string.Empty;
}
