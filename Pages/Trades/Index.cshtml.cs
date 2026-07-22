using System.Collections.Generic;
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
    public class IndexModel : PageModel
    {
        private readonly ITradeService _tradeService;
        private readonly UserManager<ApplicationUser> _userManager;

        public IndexModel(ITradeService tradeService, UserManager<ApplicationUser> userManager)
        {
            _tradeService = tradeService;
            _userManager = userManager;
        }

        public List<Trade> Trades { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            Trades = await _tradeService.GetAllTradesAsync(userId);
            return Page();
        }
    }
}