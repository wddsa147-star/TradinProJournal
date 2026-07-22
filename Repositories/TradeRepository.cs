using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TradinProJournal.Core.Entities;
using TradinProJournal.Core.Interfaces.Repositories;
using TradinProJournal.Infrastructure.Data;

namespace TradinProJournal.Infrastructure.Repositories
{
    public class TradeRepository : Repository<Trade>, ITradeRepository
    {
        public TradeRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Trade>> GetAllByUserIdAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(t => t.Strategy)
                .Include(t => t.TradeTags)
                    .ThenInclude(tt => tt.Tag)
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.EntryDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<Trade?> GetByIdAndUserIdAsync(int id, string userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(t => t.Strategy)
                .Include(t => t.TradeTags)
                    .ThenInclude(tt => tt.Tag)
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId, cancellationToken);
        }

        public async Task<IEnumerable<Trade>> GetTradesByDateRangeAsync(string userId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(t => t.Strategy)
                .Include(t => t.TradeTags)
                    .ThenInclude(tt => tt.Tag)
                .Where(t => t.UserId == userId && t.EntryDate >= startDate && t.EntryDate <= endDate)
                .OrderByDescending(t => t.EntryDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<int> GetTradeCountByUserIdAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(t => t.UserId == userId)
                .CountAsync(cancellationToken);
        }
    }
}