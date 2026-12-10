
using Shared.Core;

namespace Shared.Application
{
    public interface ICommandBus
    {
        Task Dispatch<T>(T command, CancellationToken cancellationToken = default) where T : ICommand;
    }
}
