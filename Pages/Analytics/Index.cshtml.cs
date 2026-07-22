using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TradinProJournal.Models;
using TradinProJournal.Services;

namespace TradinProJournal.Pages.Analytics
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ITradeService _tradeService;
        private readonly UserManager<ApplicationUser> _userManager;

        public IndexModel(ITradeService tradeService, UserManager<ApplicationUser> userManager)
        {
            _tradeService = tradeService;
            _userManager = userManager;
        }

        public decimal TotalNetPnL { get; set; }
        public int TotalTrades { get; set; }
        public int WinningTrades { get; set; }
        public int LosingTrades { get; set; }
        public decimal WinRate { get; set; }
        public decimal ProfitFactor { get; set; }
        public decimal AverageWin { get; set; }
        public decimal AverageLoss { get; set; }
        public decimal MaxWin { get; set; }
        public decimal MaxLoss { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var trades = await _tradeService.GetAllTradesAsync(userId);
            var closedTrades = trades.Where(t => t.Status == TradeStatus.Win || t.Status == TradeStatus.Loss).ToList();

            TotalTrades = closedTrades.Count;
            TotalNetPnL = closedTrades.Sum(t => t.NetPnL);

            WinningTrades = closedTrades.Count(t => t.Status == TradeStatus.Win);
            LosingTrades = closedTrades.Count(t => t.Status == TradeStatus.Loss);

            WinRate = TotalTrades > 0 ? (decimal)WinningTrades / TotalTrades * 100 : 0;

            var totalWins = closedTrades.Where(t => t.NetPnL > 0).Sum(t => t.NetPnL);
            var totalLosses = Math.Abs(closedTrades.Where(t => t.NetPnL < 0).Sum(t => t.NetPnL));
            ProfitFactor = totalLosses > 0 ? totalWins / totalLosses : totalWins > 0 ? totalWins : 0;

            AverageWin = WinningTrades > 0 ? totalWins / WinningTrades : 0;
            AverageLoss = LosingTrades > 0 ? totalLosses / LosingTrades : 0;

            MaxWin = closedTrades.Any() ? closedTrades.Max(t => t.NetPnL) : 0;
            MaxLoss = closedTrades.Any() ? closedTrades.Min(t => t.NetPnL) : 0;

            return Page();
        }
    }
}