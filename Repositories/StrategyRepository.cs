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
    public class TagRepository : Repository<Tag>, ITagRepository
    {
        public TagRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Tag>> GetAllByUserIdAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(t => t.TradeTags)
                .Where(t => t.UserId == userId)
                .OrderBy(t => t.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Tag>> GetActiveTagsByUserIdAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(t => t.UserId == userId && t.IsActive)
                .OrderBy(t => t.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<Tag?> GetByIdAndUserIdAsync(int id, string userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(t => t.TradeTags)
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId, cancellationToken);
        }

        public async Task<bool> ExistsByNameAsync(string userId, string name, int? excludeId = null, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AnyAsync(t => t.UserId == userId && t.Name.ToLower() == name.ToLower() && (!excludeId.HasValue || t.Id != excludeId.Value), cancellationToken);
        }
    }
}