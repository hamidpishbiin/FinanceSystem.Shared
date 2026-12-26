using System.Text.Json;
using MassTransit;
using Shared.Core;
using Shared.Core.Messaging;

namespace Shared.MassTransit;

public abstract class ConsumerBase<TMessage>(
	IInboxRepository inboxRepository,
	ILoggerService logger) : IConsumer<TMessage> where TMessage : BaseConsumerContract
{
	async Task IConsumer<TMessage>.Consume(ConsumeContext<TMessage> context)
	{
		logger.Information($"Received event with messageId {context.MessageId} and eventId {context.Message.EventId}");
		
		ArgumentException.ThrowIfNullOrWhiteSpace(context.Message.EventId);

		inboxRepository.Add(new Inbox()
		{
			EventId = context.Message.EventId,
			ConsumerName = GetType().Name,
			CreatedAt = DateTime.UtcNow,
			PayLoad = JsonSerializer.Serialize(context.Message)
		});

		await ConsumeMessage(context);
	}

	protected abstract Task ConsumeMessage(ConsumeContext<TMessage> context);
}