using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.Models;

namespace TradinProJournal.Core.Interfaces
{
    public interface IErrorLogRepository : IRepository<ErrorLog>
    {
        Task<IEnumerable<ErrorLog>> GetRecentLogsAsync(int count = 100, CancellationToken cancellationToken = default);
        Task<IEnumerable<ErrorLog>> GetUnresolvedLogsAsync(CancellationToken cancellationToken = default);
        Task<IEnumerable<ErrorLog>> GetLogsByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    }
}