using System.Threading.Tasks;
using TradinProJournal.Models;

namespace TradinProJournal.Services
{
    public interface ISettingsService
    {
        Task<UserSettings> GetUserSettingsAsync(string userId);

        Task<UserSettings> UpdateUserSettingsAsync(UserSettings settings, string userId);

        Task<UserSettings> GetOrCreateDefaultSettingsAsync(string userId);
    }
}