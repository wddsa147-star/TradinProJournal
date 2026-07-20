using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

using TradinProJournal.Data;
using TradinProJournal.Models;


namespace TradinProJournal.Pages
{

    [Authorize]
    public class EditTradeModel : PageModel
    {

        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _environment;



        public EditTradeModel(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment environment)
        {
            _context = context;
            _userManager = userManager;
            _environment = environment;
        }



        [BindProperty]
        public Trade Trade { get; set; } = new();



        [BindProperty]
        public IFormFile? Screenshot { get; set; }



        // ==========================================
        // GET
        // ==========================================

        public async Task<IActionResult> OnGetAsync(int id)
        {

            var user =
                await _userManager.GetUserAsync(User);


            if(user == null)
                return Challenge();



            var trade =
                await _context.Trades
                .FirstOrDefaultAsync(t =>
                    t.Id == id &&
                    t.UserId == user.Id);



            if(trade == null)
                return NotFound();



            Trade = trade;


            return Page();

        }




        // ==========================================
        // POST
        // ==========================================

        public async Task<IActionResult> OnPostAsync()
        {

            if(!ModelState.IsValid)
                return Page();



            var user =
                await _userManager.GetUserAsync(User);



            if(user == null)
                return Challenge();




            var existingTrade =
                await _context.Trades
                .FirstOrDefaultAsync(t =>
                    t.Id == Trade.Id &&
                    t.UserId == user.Id);



            if(existingTrade == null)
                return NotFound();





            // ======================================
            // UPDATE BASIC DATA
            // ======================================


            existingTrade.Symbol =
                Trade.Symbol;


            existingTrade.Market =
                Trade.Market;


            existingTrade.Side =
                Trade.Side;


            existingTrade.Strategy =
                Trade.Strategy;


            existingTrade.Setup =
                Trade.Setup;


            existingTrade.Session =
                Trade.Session;


            existingTrade.TimeFrame =
                Trade.TimeFrame;




            // ======================================
            // PRICE DATA
            // ======================================


            existingTrade.EntryPrice =
                Trade.EntryPrice;


            existingTrade.ExitPrice =
                Trade.ExitPrice;


            existingTrade.Quantity =
                Trade.Quantity;


            existingTrade.StopLoss =
                Trade.StopLoss;


            existingTrade.TakeProfit =
                Trade.TakeProfit;



            existingTrade.LotSize =
                Trade.LotSize;


            existingTrade.RiskPercent =
                Trade.RiskPercent;



            // ======================================
            // COSTS
            // ======================================


            existingTrade.Commission =
                Trade.Commission;


            existingTrade.Fees =
                Trade.Fees;


            existingTrade.Swap =
                Trade.Swap;



            existingTrade.EntryDate =
                Trade.EntryDate;



            existingTrade.Notes =
                Trade.Notes;


            existingTrade.Tags =
                Trade.Tags;



            existingTrade.Emotion =
                Trade.Emotion;


            existingTrade.ConfidenceLevel =
                Trade.ConfidenceLevel;


            existingTrade.DisciplineScore =
                Trade.DisciplineScore;



            existingTrade.Mistake =
                Trade.Mistake;


            existingTrade.LessonLearned =
                Trade.LessonLearned;



            existingTrade.UpdatedAt =
                DateTime.UtcNow;            // ======================================
            // AUTO PNL CALCULATION
            // ======================================


            decimal pnl = 0;



            if(existingTrade.Side == "Long")
            {

                pnl =
                    (
                    existingTrade.ExitPrice -
                    existingTrade.EntryPrice
                    )
                    *
                    existingTrade.Quantity;

            }
            else if(existingTrade.Side == "Short")
            {

                pnl =
                    (
                    existingTrade.EntryPrice -
                    existingTrade.ExitPrice
                    )
                    *
                    existingTrade.Quantity;

            }



            existingTrade.GrossProfitLoss =
                pnl;




            existingTrade.NetProfitLoss =
                pnl
                -
                existingTrade.Commission
                -
                existingTrade.Fees
                -
                existingTrade.Swap;




            // ======================================
            // RESULT
            // ======================================


            if(existingTrade.NetProfitLoss > 0)
            {

                existingTrade.Result =
                    "Win";

                existingTrade.TradeResult =
                    "Win";

            }
            else if(existingTrade.NetProfitLoss < 0)
            {

                existingTrade.Result =
                    "Loss";

                existingTrade.TradeResult =
                    "Loss";

            }
            else
            {

                existingTrade.Result =
                    "Breakeven";

                existingTrade.TradeResult =
                    "Breakeven";

            }





            // ======================================
            // R MULTIPLE
            // ======================================


            if(existingTrade.RiskAmount > 0)
            {

                existingTrade.RMultiple =
                    existingTrade.NetProfitLoss
                    /
                    existingTrade.RiskAmount;

            }
            else
            {

                existingTrade.RMultiple = 0;

            }





            // ======================================
            // RR RATIO
            // ======================================


            if(existingTrade.EntryPrice > 0 &&
               existingTrade.StopLoss > 0 &&
               existingTrade.TakeProfit > 0)
            {

                decimal risk =
                    Math.Abs(
                    existingTrade.EntryPrice -
                    existingTrade.StopLoss);



                decimal reward =
                    Math.Abs(
                    existingTrade.TakeProfit -
                    existingTrade.EntryPrice);



                if(risk > 0)
                {

                    existingTrade.RiskRewardRatio =
                        reward / risk;

                }

            }





            // ======================================
            // RISK AMOUNT
            // ======================================


            if(existingTrade.AccountBalance > 0 &&
               existingTrade.RiskPercent > 0)
            {

                existingTrade.RiskAmount =
                    existingTrade.AccountBalance
                    *
                    (existingTrade.RiskPercent / 100);

            }





            // ======================================
            // SCREENSHOT UPLOAD
            // ======================================


            if(Screenshot != null &&
               Screenshot.Length > 0)
            {


                if(!IsImage(Screenshot))
                {

                    ModelState.AddModelError(
                        "",
                        "Only image files are allowed.");

                    return Page();

                }



                if(!IsFileSizeValid(Screenshot))
                {

                    ModelState.AddModelError(
                        "",
                        "Maximum image size is 5MB.");

                    return Page();

                }



                var folder =
                    Path.Combine(
                    _environment.WebRootPath,
                    "uploads");



                if(!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }



                var fileName =
                    Guid.NewGuid()
                    .ToString()
                    +
                    Path.GetExtension(
                    Screenshot.FileName);



                var path =
                    Path.Combine(
                    folder,
                    fileName);



                using(var stream =
                    new FileStream(
                        path,
                        FileMode.Create))
                {

                    await Screenshot.CopyToAsync(stream);

                }



                existingTrade.EntryScreenshot =
                    "/uploads/" + fileName;

            }





            // ======================================
            // SAVE
            // ======================================


            existingTrade.UpdatedAt =
                DateTime.UtcNow;



            _context.Trades.Update(existingTrade);



            await _context.SaveChangesAsync();



            TempData["Success"] =
                "Trade updated successfully.";



            return RedirectToPage(
                "/TradeHistory");

        }





        // ======================================
        // IMAGE VALIDATION
        // ======================================


        private bool IsImage(IFormFile file)
        {

            string[] extensions =
            {
                ".jpg",
                ".jpeg",
                ".png",
                ".gif",
                ".bmp",
                ".webp"
            };


            var ext =
                Path.GetExtension(file.FileName)
                .ToLowerInvariant();



            return extensions.Contains(ext);

        }




        private bool IsFileSizeValid(IFormFile file)
        {

            const long max =
                5 * 1024 * 1024;



            return file.Length <= max;

        }


    }
}