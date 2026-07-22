using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.Entities;

namespace TradinProJournal.Core.Interfaces.Repositories
{
    public interface ITagRepository : IRepository<Tag>
    {
        Task<IEnumerable<Tag>> GetAllByUserIdAsync(string userId, CancellationToken cancellationToken = default);

        Task<IEnumerable<Tag>> GetActiveTagsByUserIdAsync(string userId, CancellationToken cancellationToken = default);

        Task<Tag?> GetByIdAndUserIdAsync(int id, string userId, CancellationToken cancellationToken = default);

        Task<bool> ExistsByNameAsync(string userId, string name, int? excludeId = null, CancellationToken cancellationToken = default);
    }
}