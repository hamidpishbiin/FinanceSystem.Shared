namespace Shared.Core.Messaging;

public interface IInboxRepository
{
	void Add(Inbox entity);
}