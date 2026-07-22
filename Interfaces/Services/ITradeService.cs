using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.ViewModels.Trades;

namespace TradinProJournal.Core.Interfaces.Services
{
    public interface ITradeService
    {
        Task<IEnumerable<TradeSummaryViewModel>> GetAllTradesAsync(string userId, CancellationToken cancellationToken = default);
        
        Task<PagedResultViewModel<TradeSummaryViewModel>> GetPagedTradesAsync(string userId, TradeFilterViewModel filter, int pageNumber, int pageSize, CancellationToken cancellationToken = default);

        Task<TradeDetailViewModel?> GetTradeDetailsAsync(int id, string userId, CancellationToken cancellationToken = default);

        Task<int> CreateTradeAsync(TradeCreateEditViewModel model, string userId, CancellationToken cancellationToken = default);

        Task UpdateTradeAsync(TradeCreateEditViewModel model, string userId, CancellationToken cancellationToken = default);

        Task DeleteTradeAsync(int id, string userId, CancellationToken cancellationToken = default);

        Task<TradeCreateEditViewModel?> GetTradeForEditAsync(int id, string userId, CancellationToken cancellationToken = default);
    }
}