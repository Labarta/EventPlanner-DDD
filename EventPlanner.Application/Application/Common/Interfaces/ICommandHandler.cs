using System.Threading;
using System.Threading.Tasks;

namespace EventPlanner.Application.Common.Interfaces;

public interface ICommandHandler<in TCommand> where TCommand : ICommand
{
    Task Handle(TCommand command, CancellationToken cancellationToken = default);
}
