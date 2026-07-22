using Microsoft.EntityFrameworkCore;
using TradinProJournal.Data;
using TradinProJournal.Models;

namespace TradinProJournal.Services
{
    public class CalendarService
    {
        private readonly ApplicationDbContext _context;

        public CalendarService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<CalendarMonthViewModel> GetMonthDataAsync(string userId, int year, int month)
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1);

            var trades = await _context.Trades
                .AsNoTracking()
                .Where(t => t.UserId == userId && !t.IsDeleted && t.Status != TradeStatus.Open && t.TradeDate >= startDate && t.TradeDate < endDate)
                .ToListAsync();

            var dailyGroups = trades
                .GroupBy(t => t.TradeDate.Date)
                .ToDictionary(g => g.Key, g => g.ToList());

            var model = new CalendarMonthViewModel { Year = year, Month = month };

            // Monday first calendar offset
            int firstDayOffset = (int)startDate.DayOfWeek;
            if (firstDayOffset == 0) firstDayOffset = 6;
            else firstDayOffset -= 1;

            // Previous month padding
            for (int i = firstDayOffset; i > 0; i--)
            {
                var date = startDate.AddDays(-i);
                model.Days.Add(new CalendarDayViewModel { Date = date, IsCurrentMonth = false });
            }

            // Current month
            for (var date = startDate; date < endDate; date = date.AddDays(1))
            {
                var dayTrades = dailyGroups.TryGetValue(date, out var list) ? list : new List<Trade>();
                model.Days.Add(new CalendarDayViewModel
                {
                    Date = date,
                    IsCurrentMonth = true,
                    TotalTrades = dayTrades.Count,
                    NetPnL = dayTrades.Sum(t => t.NetPnL),
                    WinRate = dayTrades.Any() ? Math.Round((decimal)dayTrades.Count(t => t.NetPnL > 0) / dayTrades.Count * 100, 2) : 0,
                    Drawdown = dayTrades.Where(t => t.NetPnL < 0).Sum(t => Math.Abs(t.NetPnL)),
                    ScreenshotCount = dayTrades.Count(t => !string.IsNullOrEmpty(t.ScreenshotPath)),
                    PsychologyStatus = dayTrades.Where(t => !string.IsNullOrEmpty(t.PsychologyStatus)).Select(t => t.PsychologyStatus).FirstOrDefault()
                });
            }

            // Next month padding
            int remaining = 7 - (model.Days.Count % 7);
            if (remaining < 7)
            {
                for (int i = 0; i < remaining; i++)
                {
                    model.Days.Add(new CalendarDayViewModel { Date = endDate.AddDays(i), IsCurrentMonth = false });
                }
            }

            return model;
        }
    }
}