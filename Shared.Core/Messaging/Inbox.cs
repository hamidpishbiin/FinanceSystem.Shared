namespace Shared.Core.Messaging;

public class Inbox
{
	public string EventId { get; set; } = string.Empty;
	public string ConsumerName { get; set; } = string.Empty;
	public string PayLoad { get; set; } = string.Empty;
	public DateTime CreatedAt { get; set; }
}