using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.ViewModels.Strategies;

namespace TradinProJournal.Core.Interfaces.Services
{
    public interface IStrategyService
    {
        Task<IEnumerable<StrategyViewModel>> GetAllStrategiesAsync(string userId, CancellationToken cancellationToken = default);

        Task<IEnumerable<StrategyViewModel>> GetActiveStrategiesAsync(string userId, CancellationToken cancellationToken = default);

        Task<StrategyDetailViewModel?> GetStrategyDetailsAsync(int id, string userId, CancellationToken cancellationToken = default);

        Task<bool> StrategyNameExistsAsync(string userId, string name, int? excludeId = null, CancellationToken cancellationToken = default);

        Task<int> CreateStrategyAsync(StrategyCreateEditViewModel model, string userId, CancellationToken cancellationToken = default);

        Task UpdateStrategyAsync(StrategyCreateEditViewModel model, string userId, CancellationToken cancellationToken = default);

        Task DeleteStrategyAsync(int id, string userId, CancellationToken cancellationToken = default);

        Task<StrategyCreateEditViewModel?> GetStrategyForEditAsync(int id, string userId, CancellationToken cancellationToken = default);
    }
}