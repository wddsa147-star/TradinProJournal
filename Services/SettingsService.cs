using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TradinProJournal.Data;
using TradinProJournal.Models;

namespace TradinProJournal.Services
{
    public class SettingsService : ISettingsService
    {
        private readonly ApplicationDbContext _context;

        public SettingsService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<UserSettings> GetUserSettingsAsync(string userId)
        {
            return await GetOrCreateDefaultSettingsAsync(userId);
        }

        public async Task<UserSettings> GetOrCreateDefaultSettingsAsync(string userId)
        {
            var settings = await _context.UserSettings
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (settings == null)
            {
                settings = new UserSettings
                {
                    UserId = userId,
                    DefaultAccountBalance = 10000.00m,
                    DefaultRiskPercent = 1.00m,
                    BaseCurrency = "USD",
                    DarkModeEnabled = true,
                    EnableEmailNotifications = true,
                    EnableRiskAlerts = true
                };

                _context.UserSettings.Add(settings);
                await _context.SaveChangesAsync();
            }

            return settings;
        }

        public async Task<UserSettings> UpdateUserSettingsAsync(UserSettings settings, string userId)
        {
            var existingSettings = await _context.UserSettings
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (existingSettings == null)
            {
                settings.UserId = userId;
                _context.UserSettings.Add(settings);
            }
            else
            {
                existingSettings.DefaultAccountBalance = settings.DefaultAccountBalance;
                existingSettings.DefaultRiskPercent = settings.DefaultRiskPercent;
                existingSettings.BaseCurrency = settings.BaseCurrency;
                existingSettings.DarkModeEnabled = settings.DarkModeEnabled;
                existingSettings.EnableEmailNotifications = settings.EnableEmailNotifications;
                existingSettings.EnableRiskAlerts = settings.EnableRiskAlerts;
                existingSettings.PreferredTimeframe = settings.PreferredTimeframe;
                existingSettings.PreferredBroker = settings.PreferredBroker;
            }

            await _context.SaveChangesAsync();
            return existingSettings ?? settings;
        }
    }
}