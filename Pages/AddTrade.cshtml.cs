using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using TradinProJournal.Data;
using TradinProJournal.Models;


namespace TradinProJournal.Pages
{
    public class AddTradeModel : PageModel
    {

        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;


        public AddTradeModel(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }





        // ==========================================
        // MODEL
        // ==========================================


        [BindProperty]
        public Trade Trade { get; set; } = new();







        // ==========================================
        // GET
        // ==========================================


        public async Task<IActionResult> OnGetAsync()
        {

            var user =
                await _userManager.GetUserAsync(User);



            if(user == null)
                return Challenge();




            Trade.EntryDate =
                DateTime.Now;




            Trade.TradeId =
                GenerateTradeId();



            Trade.Side =
                "Long";



            return Page();

        }








        // ==========================================
        // POST
        // ==========================================


        public async Task<IActionResult> OnPostAsync()
        {


            var user =
                await _userManager.GetUserAsync(User);



            if(user == null)
                return Challenge();






            // ===============================
            // REMOVE OPTIONAL VALIDATION
            // ===============================


            ModelState.Remove("Trade.AccountType");
            ModelState.Remove("Trade.Broker");
            ModelState.Remove("Trade.Market");
            ModelState.Remove("Trade.Strategy");
            ModelState.Remove("Trade.Setup");
            ModelState.Remove("Trade.Notes");
            ModelState.Remove("Trade.Tags");






            if(!ModelState.IsValid)
            {
                return Page();
            }







            // ===============================
            // USER
            // ===============================


            Trade.UserId =
                user.Id;







            // ===============================
            // DEFAULT VALUES
            // ===============================


            if(string.IsNullOrWhiteSpace(Trade.TradeId))
            {
                Trade.TradeId =
                    GenerateTradeId();
            }




            if(Trade.EntryDate == default)
            {
                Trade.EntryDate =
                    DateTime.Now;
            }




            Trade.Symbol ??=
                "Unknown";



            Trade.Side ??=
                "Long";








            // ===============================
            // DATE
            // ===============================


            Trade.CreatedAt =
                DateTime.UtcNow;



            Trade.UpdatedAt =
                DateTime.UtcNow;            // ==========================================
            // AUTO P/L CALCULATION
            // ==========================================


            if(Trade.ExitPrice > 0 &&
               Trade.EntryPrice > 0 &&
               Trade.Quantity > 0)
            {

                decimal calculatedPnl = 0;



                if(Trade.Side == "Long")
                {

                    calculatedPnl =
                        (Trade.ExitPrice -
                         Trade.EntryPrice)
                         *
                         Trade.Quantity;

                }



                else if(Trade.Side == "Short")
                {

                    calculatedPnl =
                        (Trade.EntryPrice -
                         Trade.ExitPrice)
                         *
                         Trade.Quantity;

                }




                // User value නැත්නම් විතරක් auto set

                if(Trade.GrossProfitLoss == 0)
                {
                    Trade.GrossProfitLoss =
                        calculatedPnl;
                }



                if(Trade.NetProfitLoss == 0)
                {
                    Trade.NetProfitLoss =
                        calculatedPnl
                        -
                        Trade.Commission
                        -
                        Trade.Fees
                        -
                        Trade.Swap;
                }

            }







            // ==========================================
            // RESULT
            // ==========================================


            if(Trade.NetProfitLoss > 0)
            {
                Trade.Result = "Win";
            }

            else if(Trade.NetProfitLoss < 0)
            {
                Trade.Result = "Loss";
            }

            else
            {
                Trade.Result = "Breakeven";
            }







            // ==========================================
            // RISK CALCULATION
            // ==========================================


            if(Trade.RiskAmount == 0 &&
               Trade.AccountBalance > 0 &&
               Trade.RiskPercent > 0)
            {

                Trade.RiskAmount =
                    Trade.AccountBalance *
                    (Trade.RiskPercent / 100);

            }







            // ==========================================
            // R MULTIPLE
            // ==========================================


            if(Trade.RMultiple == 0 &&
               Trade.RiskAmount > 0)
            {

                Trade.RMultiple =
                    Trade.NetProfitLoss /
                    Trade.RiskAmount;

            }







            // ==========================================
            // HOLDING TIME
            // ==========================================


            if(Trade.EntryTime.HasValue &&
               Trade.ExitTime.HasValue)
            {

                var duration =
                    Trade.ExitTime.Value -
                    Trade.EntryTime.Value;



                Trade.HoldingMinutes =
                    (int)duration.TotalMinutes;



                Trade.HoldingHours =
                    duration.TotalHours;

            }








            // ==========================================
            // STATUS
            // ==========================================


            if(Trade.ExitPrice > 0)
            {
                Trade.TradeStatus =
                    "Closed";
            }

            else
            {
                Trade.TradeStatus =
                    "Open";
            }







            // ==========================================
            // FLAGS
            // ==========================================


            Trade.IsDeleted = false;

            Trade.IsArchived = false;

            Trade.IsFavorite = false;








            // ==========================================
            // SAVE
            // ==========================================


            try
            {

                _context.Trades.Add(Trade);


                await _context.SaveChangesAsync();



                TempData["Success"] =
                    "Trade added successfully.";



                return RedirectToPage(
                    "/TradeHistory");

            }


            catch(Exception ex)
            {

                Console.WriteLine(ex);



                ModelState.AddModelError(
                    "",
                    "Error saving trade.");


                return Page();

            }

        }







        // ==========================================
        // TRADE ID GENERATOR
        // ==========================================


        private string GenerateTradeId()
        {

            return Guid.NewGuid()
                .ToString()
                .Substring(0,8)
                .ToUpper();

        }


    }
}