using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.ViewModels.Settings;

namespace TradinProJournal.Core.Interfaces
{
    public interface IUserSettingsService
    {
        Task<UserSettingsViewModel> GetUserSettingsAsync(string userId, CancellationToken cancellationToken = default);
        Task UpdateUserSettingsAsync(UserSettingsViewModel model, string userId, CancellationToken cancellationToken = default);
    }
}