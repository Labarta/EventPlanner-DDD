using MediatR;

namespace EventPlanner.Application.Common.Interfaces;

public interface ICommand : IRequest<Unit>
{
}
