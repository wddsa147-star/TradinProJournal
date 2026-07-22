using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.Models;

namespace TradinProJournal.Core.Interfaces
{
    public interface IUserSettingsRepository : IRepository<UserSettings>
    {
        Task<UserSettings?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    }
}