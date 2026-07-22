using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.Models;

namespace TradinProJournal.Core.Interfaces
{
    public interface IStrategyRepository : IRepository<Strategy>
    {
        Task<IEnumerable<Strategy>> GetStrategiesByUserIdAsync(string userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Strategy>> GetActiveStrategiesByUserIdAsync(string userId, CancellationToken cancellationToken = default);
        Task<Strategy?> GetStrategyWithTradesAsync(int id, string userId, CancellationToken cancellationToken = default);
        Task<bool> StrategyNameExistsAsync(string userId, string name, CancellationToken cancellationToken = default);
    }
}