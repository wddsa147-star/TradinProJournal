using Microsoft.EntityFrameworkCore;
using TradinProJournal.Data;
using TradinProJournal.Models;

namespace TradinProJournal.Services
{
    public class NotificationService
    {
        private readonly ApplicationDbContext _context;


        public NotificationService(
            ApplicationDbContext context)
        {
            _context = context;
        }



        // ==========================================
        // CREATE NOTIFICATION
        // ==========================================

        public async Task CreateAsync(
            string userId,
            string title,
            string message,
            string type = "Info",
            bool important = false,
            string? link = null)
        {

            var notification = new Notification
            {
                UserId = userId,

                Title = title,

                Message = message,

                Type = type,

                IsImportant = important,

                Link = link,

                CreatedAt = DateTime.UtcNow
            };


            await _context.Notifications
                .AddAsync(notification);


            await _context.SaveChangesAsync();
        }





        // ==========================================
        // GET USER NOTIFICATIONS
        // ==========================================

        public async Task<List<Notification>>
            GetUserNotificationsAsync(
                string userId)
        {

            return await _context.Notifications
                .Where(x =>
                    x.UserId == userId)

                .OrderByDescending(x =>
                    x.CreatedAt)

                .ToListAsync();
        }





        // ==========================================
        // GET UNREAD COUNT
        // ==========================================

        public async Task<int>
            GetUnreadCountAsync(
                string userId)
        {

            return await _context.Notifications

                .Where(x =>
                    x.UserId == userId
                    &&
                    !x.IsRead)

                .CountAsync();
        }





        // ==========================================
        // MARK AS READ
        // ==========================================

        public async Task MarkAsReadAsync(
            int id,
            string userId)
        {

            var notification =
                await _context.Notifications
                .FirstOrDefaultAsync(x =>
                    x.Id == id
                    &&
                    x.UserId == userId);



            if(notification == null)
                return;



            notification.IsRead = true;


            notification.ReadAt =
                DateTime.UtcNow;



            await _context.SaveChangesAsync();
        }





        // ==========================================
        // MARK ALL READ
        // ==========================================

        public async Task MarkAllReadAsync(
            string userId)
        {

            var notifications =
                await _context.Notifications

                .Where(x =>
                    x.UserId == userId
                    &&
                    !x.IsRead)

                .ToListAsync();



            foreach(var item in notifications)
            {
                item.IsRead = true;

                item.ReadAt =
                    DateTime.UtcNow;
            }



            await _context.SaveChangesAsync();
        }





        // ==========================================
        // DELETE
        // ==========================================

        public async Task DeleteAsync(
            int id,
            string userId)
        {

            var notification =
                await _context.Notifications
                .FirstOrDefaultAsync(x =>
                    x.Id == id
                    &&
                    x.UserId == userId);



            if(notification == null)
                return;



            _context.Notifications
                .Remove(notification);



            await _context.SaveChangesAsync();
        }





        // ==========================================
        // AUTO DAILY REVIEW ALERT
        // ==========================================

        public async Task CreateDailyReviewAsync(
            string userId)
        {

            await CreateAsync(
                userId,

                "Daily Trading Review",

                "Remember to review today's trades and psychology.",

                "Reminder",

                true,

                "/Trades/TradeHistory"
            );
        }





        // ==========================================
        // AI COACH ALERT
        // ==========================================

        public async Task CreateAIReviewAlertAsync(
            string userId,
            int tradeId)
        {

            await CreateAsync(
                userId,

                "AI Trade Review Ready",

                "Your AI trading analysis is available.",

                "AI",

                false,

                $"/AI/Review/{tradeId}"
            );
        }
    }
}