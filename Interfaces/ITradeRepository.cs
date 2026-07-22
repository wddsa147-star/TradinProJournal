using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.Models;

namespace TradinProJournal.Core.Interfaces
{
    public interface ITradeRepository : IRepository<Trade>
    {
        Task<IEnumerable<Trade>> GetTradesByUserIdAsync(string userId, CancellationToken cancellationToken = default);
        Task<Trade?> GetTradeWithDetailsAsync(int id, CancellationToken cancellationToken = default);
        Task<(IEnumerable<Trade> Trades, int TotalCount)> GetPagedTradesAsync(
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
    }
}