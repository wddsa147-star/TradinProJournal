using System;
using System.Threading;
using System.Threading.Tasks;

namespace TradinProJournal.Core.Interfaces
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        ITradeRepository Trades { get; }
        IStrategyRepository Strategies { get; }
        ITagRepository Tags { get; }
        IUserSettingsRepository UserSettings { get; }
        IErrorLogRepository ErrorLogs { get; }

        Task<int> CompleteAsync(CancellationToken cancellationToken = default);
    }
}