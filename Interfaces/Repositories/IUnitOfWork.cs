using System.Threading;
using System.Threading.Tasks;

namespace TradinProJournal.Core.Interfaces.Repositories
{
    public interface IUnitOfWork
    {
        ITradeRepository Trades { get; }
        
        IStrategyRepository Strategies { get; }
        
        ITagRepository Tags { get; }

        IErrorLogRepository ErrorLogs { get; }

        Task<int> CompleteAsync(
            CancellationToken cancellationToken = default);
    }
}