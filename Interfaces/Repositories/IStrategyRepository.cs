using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.Entities;

namespace TradinProJournal.Core.Interfaces.Repositories
{
    public interface IStrategyRepository : IRepository<Strategy>
    {
        Task<IEnumerable<Strategy>> GetAllByUserIdAsync(string userId, CancellationToken cancellationToken = default);

        Task<IEnumerable<Strategy>> GetActiveStrategiesByUserIdAsync(string userId, CancellationToken cancellationToken = default);

        Task<Strategy?> GetByIdAndUserIdAsync(int id, string userId, CancellationToken cancellationToken = default);

        Task<bool> ExistsByNameAsync(string userId, string name, int? excludeId = null, CancellationToken cancellationToken = default);
    }
}