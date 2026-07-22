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
    public class DetailsModel : PageModel
    {
        private readonly ITradeService _tradeService;
        private readonly UserManager<ApplicationUser> _userManager;

        public DetailsModel(ITradeService tradeService, UserManager<ApplicationUser> userManager)
        {
            _tradeService = tradeService;
            _userManager = userManager;
        }

        public Trade Trade { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var trade = await _tradeService.GetTradeByIdAsync(id, userId);
            if (trade == null)
            {
                return NotFound();
            }

            Trade = trade;
            return Page();
        }
    }
}