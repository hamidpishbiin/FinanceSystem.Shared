namespace Shared.Core.Messaging;

public class Inbox 
{
	public Guid EventId { get; set; }
	public string ConsumerName { get; set; } = string.Empty;
	public DateTime ConsumedAt { get; set; } = DateTime.UtcNow;
}