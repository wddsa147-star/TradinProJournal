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
    public class TagRepository : ITagRepository
    {
        private readonly ApplicationDbContext _context;

        public TagRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Tag>> GetAllByUserIdAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await _context.Tags
                .Include(t => t.TradeTags)
                    .ThenInclude(tt => tt.Trade)
                .Where(t => t.UserId == userId && !t.IsDeleted)
                .AsSplitQuery()
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Tag>> GetActiveTagsByUserIdAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await _context.Tags
                .Include(t => t.TradeTags)
                    .ThenInclude(tt => tt.Trade)
                .Where(t => t.UserId == userId && !t.IsDeleted && t.IsActive)
                .AsSplitQuery()
                .ToListAsync(cancellationToken);
        }

        public async Task<Tag?> GetByIdAndUserIdAsync(int id, string userId, CancellationToken cancellationToken = default)
        {
            return await _context.Tags
                .Include(t => t.TradeTags)
                    .ThenInclude(tt => tt.Trade)
                .AsSplitQuery()
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId && !t.IsDeleted, cancellationToken);
        }

        public async Task<Tag?> GetTrackedByIdAndUserIdAsync(int id, string userId, CancellationToken cancellationToken = default)
        {
            return await _context.Tags
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId && !t.IsDeleted, cancellationToken);
        }

        public async Task<bool> ExistsByNameAsync(string userId, string name, int? excludeId = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Tags.Where(t => t.UserId == userId && !t.IsDeleted && t.Name.ToLower() == name.ToLower());

            if (excludeId.HasValue)
            {
                query = query.Where(t => t.Id != excludeId.Value);
            }

            return await query.AnyAsync(cancellationToken);
        }

        public async Task AddAsync(Tag tag, CancellationToken cancellationToken = default)
        {
            await _context.Tags.AddAsync(tag, cancellationToken);
        }

        public void Update(Tag tag)
        {
            _context.Tags.Update(tag);
        }
    }
}