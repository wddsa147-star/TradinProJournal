using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TradinProJournal.Models;
using TradinProJournal.Services;

namespace TradinProJournal.Pages.Trades
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly ITradeService _tradeService;
        private readonly UserManager<ApplicationUser> _userManager;

        public CreateModel(ITradeService tradeService, UserManager<ApplicationUser> userManager)
        {
            _tradeService = tradeService;
            _userManager = userManager;
        }

        [BindProperty]
        public Trade Trade { get; set; } = new();

        public IActionResult OnGet()
        {
            Trade.EntryDate = DateTime.Now;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            Trade.UserId = userId;

            // Calculate Net PnL if ExitPrice is provided
            if (Trade.ExitPrice.HasValue)
            {
                var priceDiff = Trade.Type == TradeType.Buy 
                    ? Trade.ExitPrice.Value - Trade.EntryPrice 
                    : Trade.EntryPrice - Trade.ExitPrice.Value;
                
                Trade.NetPnL = (priceDiff * Trade.Quantity) - Trade.Commission;
            }

            await _tradeService.CreateTradeAsync(Trade);

            TempData["SuccessMessage"] = "Trade logged successfully.";
            return RedirectToPage("./Index");
        }
    }
}