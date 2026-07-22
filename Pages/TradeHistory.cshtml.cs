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

namespace TradinProJournal.Pages
{
    [Authorize]
    public class TradeHistoryModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TradeHistoryModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<Trade> Trades { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string PairFilter { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string StrategyFilter { get; set; } = string.Empty;

        public async Task OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return;

            var query = _context.Trades
                .Where(t => t.UserId == user.Id)
                .Include(t => t.TradeTags)
                .Include(t => t.TradeImages)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                query = query.Where(t => t.Pair.Contains(SearchTerm) || t.Notes.Contains(SearchTerm) || t.Setup.Contains(SearchTerm));
            }

            if (!string.IsNullOrWhiteSpace(PairFilter))
            {
                query = query.Where(t => t.Pair == PairFilter);
            }

            if (!string.IsNullOrWhiteSpace(StrategyFilter))
            {
                query = query.Where(t => t.Strategy == StrategyFilter);
            }

            Trades = await query.OrderByDescending(t => t.ExecutionTime).ToListAsync();
        }

        public async Task<IActionResult> OnPostDuplicateAsync(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var trade = await _context.Trades.FirstOrDefaultAsync(t => t.Id == id && t.UserId == user!.Id);

            if (trade == null) return NotFound();

            var newTrade = new Trade
            {
                UserId = user!.Id,
                Pair = trade.Pair,
                Market = trade.Market,
                Direction = trade.Direction,
                EntryPrice = trade.EntryPrice,
                StopLoss = trade.StopLoss,
                TakeProfit = trade.TakeProfit,
                LotSize = trade.LotSize,
                RiskPercentage = trade.RiskPercentage,
                Strategy = trade.Strategy,
                Setup = trade.Setup,
                Session = trade.Session,
                Notes = $"Duplicate of #{trade.Id}. " + trade.Notes,
                ExecutionTime = DateTime.UtcNow,
                Status = TradeStatus.Open
            };

            _context.Trades.Add(newTrade);
            await _context.SaveChangesAsync();
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var trade = await _context.Trades.FirstOrDefaultAsync(t => t.Id == id && t.UserId == user!.Id);

            if (trade != null)
            {
                _context.Trades.Remove(trade);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}