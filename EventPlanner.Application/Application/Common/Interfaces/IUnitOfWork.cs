using System.Threading;
using System.Threading.Tasks;

namespace EventPlanner.Application.Common.Interfaces;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
