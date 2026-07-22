using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.Interfaces.Repositories;
using TradinProJournal.Infrastructure.Data;

namespace TradinProJournal.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        
        public ITradeRepository Trades { get; }
        public IStrategyRepository Strategies { get; }
        public ITagRepository Tags { get; }
        public IErrorLogRepository ErrorLogs { get; }

        public UnitOfWork(
            ApplicationDbContext context,
            ITradeRepository tradeRepository,
            IStrategyRepository strategyRepository,
            ITagRepository tagRepository,
            IErrorLogRepository errorLogRepository)
        {
            _context = context;
            Trades = tradeRepository;
            Strategies = strategyRepository;
            Tags = tagRepository;
            ErrorLogs = errorLogRepository;
        }

        public async Task<int> CompleteAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
    }
}