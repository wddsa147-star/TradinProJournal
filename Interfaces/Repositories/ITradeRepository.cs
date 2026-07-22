using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.Entities;

namespace TradinProJournal.Core.Interfaces.Repositories
{
    public interface ITradeRepository : IRepository<Trade>
    {
        Task<IEnumerable<Trade>> GetAllByUserIdAsync(string userId, CancellationToken cancellationToken = default);

        Task<Trade?> GetByIdAndUserIdAsync(int id, string userId, CancellationToken cancellationToken = default);

        Task<IEnumerable<Trade>> GetTradesByDateRangeAsync(string userId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);

        Task<int> GetTradeCountByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    }
}