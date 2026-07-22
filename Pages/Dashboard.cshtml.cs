using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TradinProJournal.Data;
using TradinProJournal.Models;
using TradinProJournal.Services;

namespace TradinProJournal.Pages
{
    [Authorize]
    public class DashboardModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly TradingAnalyticsService _analyticsService;

        public DashboardModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager, TradingAnalyticsService analyticsService)
        {
            _context = context;
            _userManager = userManager;
            _analyticsService = analyticsService;
        }

        public DashboardMetrics Metrics { get; set; } = new();
        public List<Trade> RecentTrades { get; set; } = new();
        public string CalendarEventsJson { get; set; } = "[]";

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToPage("/Account/Login");

            var settings = await _context.UserSettings.FirstOrDefaultAsync(s => s.UserId == user.Id);
            decimal target = settings?.MonthlyTargetProfit ?? 5000m;

            var trades = await _context.Trades
                .Where(t => t.UserId == user.Id)
                .Include(t => t.TradeTags)
                .Include(t => t.TradeImages)
                .ToListAsync();

            Metrics = _analyticsService.CalculateDashboardMetrics(trades, target);
            RecentTrades = trades.OrderByDescending(t => t.ExecutionTime).Take(5).ToList();

            // Prepare calendar events
            var groupedByDate = trades
                .Where(t => t.Status == TradeStatus.Closed)
                .GroupBy(t => (t.CloseTime ?? t.ExecutionTime).ToString("yyyy-MM-dd"))
                .Select(g => new
                {
                    date = g.Key,
                    totalProfit = g.Sum(t => t.ProfitLoss - t.Commission - t.Swap - t.Fees),
                    tradeCount = g.Count(),
                    winRate = Math.Round((decimal)g.Count(t => t.ProfitLoss > 0) / g.Count() * 100, 1),
                    color = g.Sum(t => t.ProfitLoss) > 0 ? "#10b981" : (g.Sum(t => t.ProfitLoss) < 0 ? "#ef4444" : "#f59e0b")
                });

            CalendarEventsJson = System.Text.Json.JsonSerializer.Serialize(groupedByDate);
            return Page();
        }
    }
}