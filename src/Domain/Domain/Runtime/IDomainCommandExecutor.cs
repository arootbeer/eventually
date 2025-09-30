using System.Threading;
using System.Threading.Tasks;
using Eventually.Interfaces.DomainCommands;

namespace Eventually.Domain.Runtime
{
    public interface IDomainCommandExecutor
    {
        Task<DomainCommandResponse> ExecuteAsync(DomainCommand command, CancellationToken cancellationToken = default);
    }
}