using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.Models;

namespace TradinProJournal.Core.Interfaces
{
    public interface ITagRepository : IRepository<Tag>
    {
        Task<IEnumerable<Tag>> GetTagsByUserIdAsync(string userId, CancellationToken cancellationToken = default);
        Task<Tag?> GetTagWithTradesAsync(int id, string userId, CancellationToken cancellationToken = default);
        Task<bool> TagNameExistsAsync(string userId, string name, CancellationToken cancellationToken = default);
    }
}