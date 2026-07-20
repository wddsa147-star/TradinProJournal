using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

using TradinProJournal.Data;
using TradinProJournal.Models;


namespace TradinProJournal.Pages.Trades
{
    [Authorize]
    public class DeleteModel : PageModel
    {

        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;



        public DeleteModel(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }



        public Trade Trade { get; set; } = new();




        // =====================================
        // LOAD DELETE PAGE
        // =====================================

        public async Task<IActionResult> OnGetAsync(int id)
        {

            var user =
                await _userManager.GetUserAsync(User);



            if(user == null)
            {
                return Challenge();
            }



            Trade =
                await _context.Trades
                .FirstOrDefaultAsync(t =>
                    t.Id == id &&
                    t.UserId == user.Id &&
                    !t.IsDeleted);



            if(Trade == null)
            {
                return NotFound();
            }



            return Page();

        }





        // =====================================
        // DELETE
        // =====================================

        public async Task<IActionResult> OnPostAsync(int id)
        {

            var user =
                await _userManager.GetUserAsync(User);



            if(user == null)
            {
                return Challenge();
            }




            var trade =
                await _context.Trades
                .FirstOrDefaultAsync(t =>
                    t.Id == id &&
                    t.UserId == user.Id &&
                    !t.IsDeleted);



            if(trade == null)
            {
                return NotFound();
            }




            // Soft delete only this trade

            trade.IsDeleted = true;

            trade.DeletedAt =
                DateTime.UtcNow;


            trade.UpdatedAt =
                DateTime.UtcNow;




            await _context.SaveChangesAsync();



            TempData["Success"] =
                "Trade deleted successfully.";



            return RedirectToPage(
                "/Trades/TradeHistory");

        }

    }
}