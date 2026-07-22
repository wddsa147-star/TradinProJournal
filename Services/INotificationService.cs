using System.Collections.Generic;
using System.Threading.Tasks;
using TradinProJournal.Models;

namespace TradinProJournal.Services
{
    public interface INotificationService
    {
        Task<List<Notification>> GetUserNotificationsAsync(string userId, int count = 20);

        Task<int> GetUnreadCountAsync(string userId);

        Task CreateNotificationAsync(string userId, string title, string message, string type = "Info", string? targetUrl = null);

        Task<bool> MarkAsReadAsync(int notificationId, string userId);

        Task<bool> MarkAllAsReadAsync(string userId);

        Task<bool> DeleteNotificationAsync(int notificationId, string userId);
    }
}