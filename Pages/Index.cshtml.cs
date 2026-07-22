using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TradinProJournal.Models;
using TradinProJournal.Services;

namespace TradinProJournal.Pages
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly IAnalyticsService _analyticsService;
        private readonly ITradeService _tradeService;
        private readonly UserManager<ApplicationUser> _userManager;

        public IndexModel(IAnalyticsService analyticsService, ITradeService tradeService, UserManager<ApplicationUser> userManager)
        {
            _analyticsService = analyticsService;
            _tradeService = tradeService;
            _userManager = userManager;
        }

        public DashboardMetrics Metrics { get; set; } = new();
        public IList<Trade> RecentTrades { get; set; } = new List<Trade>();
        public List<EquityPoint> EquityCurve { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            Metrics = await _analyticsService.GetDashboardMetricsAsync(userId);
            RecentTrades = await _tradeService.GetRecentTradesAsync(userId, 5);
            EquityCurve = await _analyticsService.GetEquityAndBalanceCurveAsync(userId, 10000.00m);

            return Page();
        }
    }
}