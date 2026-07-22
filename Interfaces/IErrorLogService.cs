using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.Models;

namespace TradinProJournal.Core.Interfaces
{
    public interface IErrorLogService
    {
        Task LogErrorAsync(
            string message, 
            string? stackTrace = null, 
            string? userId = null, 
            string? source = null, 
            string severity = "Error", 
            CancellationToken cancellationToken = default);

        Task<IEnumerable<ErrorLog>> GetRecentErrorsAsync(
            int count = 100, 
            CancellationToken cancellationToken = default);

        Task<IEnumerable<ErrorLog>> GetUnresolvedErrorsAsync(
            CancellationToken cancellationToken = default);

        Task<(IEnumerable<ErrorLog> Items, int TotalCount)> GetPagedErrorsAsync(
            int pageNumber, 
            int pageSize, 
            CancellationToken cancellationToken = default);

        Task ResolveErrorAsync(
            int errorId, 
            CancellationToken cancellationToken = default);

        Task DeleteOldErrorsAsync(
            int days, 
            CancellationToken cancellationToken = default);
    }
}