using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.ViewModels.Trades;

namespace TradinProJournal.Core.Interfaces
{
    public interface ITradeService
    {
        Task<TradeListViewModel> GetPagedTradesAsync(
            string userId, 
            string? symbol, 
            string? market, 
            string? direction, 
            string? status, 
            int? strategyId, 
            DateTime? startDate, 
            DateTime? endDate, 
            int pageNumber, 
            int pageSize,
            CancellationToken cancellationToken = default);

        Task<TradeCreateEditViewModel?> GetTradeForEditAsync(int id, string userId, CancellationToken cancellationToken = default);
        Task<TradeDetailsViewModel?> GetTradeDetailsAsync(int id, string userId, CancellationToken cancellationToken = default);
        Task<int> CreateTradeAsync(TradeCreateEditViewModel model, string userId, CancellationToken cancellationToken = default);
        Task UpdateTradeAsync(TradeCreateEditViewModel model, string userId, CancellationToken cancellationToken = default);
        Task DeleteTradeAsync(int id, string userId, CancellationToken cancellationToken = default);
    }
}