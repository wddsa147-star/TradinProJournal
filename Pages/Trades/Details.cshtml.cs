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
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;


        public DetailsModel(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }



        // ==========================================
        // TRADE DATA
        // ==========================================

        public Trade Trade { get; set; } = null!;



        // ==========================================
        // GET DETAILS
        // ==========================================

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }


            var userId =
                _userManager.GetUserId(User);



            Trade =
                await _context.Trades
                .AsNoTracking()
                .FirstOrDefaultAsync(t =>
                    t.Id == id &&
                    t.UserId == userId);



            if (Trade == null)
            {
                return NotFound();
            }


            return Page();
        }



        // ==========================================
        // PERFORMANCE DATA
        // ==========================================

        public decimal RiskRewardRatio =>
            Trade != null
            ? Trade.RiskRewardRatio
            : 0;



        public decimal TotalRiskAmount =>
            Trade != null
            ? Trade.AccountRiskAmount
            : 0;



        public decimal TotalRewardAmount
        {
            get
            {
                if (Trade == null)
                    return 0;


                if (Trade.TakeProfit <= 0 ||
                    Trade.EntryPrice <= 0)
                {
                    return 0;
                }


                return Math.Abs(
                    Trade.TakeProfit -
                    Trade.EntryPrice)
                    *
                    Trade.Quantity;
            }
        }



        // ==========================================
        // PROFIT STYLE
        // ==========================================

        public string GetProfitClass(decimal value)
        {
            if (value > 0)
                return "text-success";


            if (value < 0)
                return "text-danger";


            return "text-secondary";
        }



        // ==========================================
        // RESULT BADGE
        // ==========================================

        public string GetResultBadge(string result)
        {
            return result switch
            {
                "Win" =>
                    "success",

                "Loss" =>
                    "danger",

                "Breakeven" =>
                    "warning",

                _ =>
                    "secondary"
            };
        }



        // ==========================================
        // SIDE BADGE
        // ==========================================

        public string GetSideBadge(string side)
        {
            return side switch
            {
                "Long" =>
                    "success",

                "Short" =>
                    "danger",

                _ =>
                    "secondary"
            };
        }



        // ==========================================
        // STATUS BADGE
        // ==========================================

        public string GetStatusBadge(string status)
        {
            return status switch
            {
                "Open" =>
                    "primary",

                "Closed" =>
                    "success",

                "Cancelled" =>
                    "danger",

                _ =>
                    "secondary"
            };
        }



        // ==========================================
        // DATE FORMAT
        // ==========================================

        public string FormatDate(DateTime? date)
        {
            if (date == null)
            {
                return "-";
            }


            return date.Value
                .ToString("yyyy-MM-dd HH:mm");
        }



        // ==========================================
        // MONEY FORMAT
        // ==========================================

        public string FormatMoney(decimal value)
        {
            return value.ToString("N2");
        }



        // ==========================================
        // IMAGES
        // ==========================================

        public bool HasImages()
        {
            if (Trade == null)
            {
                return false;
            }


            return
                !string.IsNullOrEmpty(Trade.ChartBefore)
                ||
                !string.IsNullOrEmpty(Trade.ChartAfter)
                ||
                !string.IsNullOrEmpty(Trade.EntryScreenshot)
                ||
                !string.IsNullOrEmpty(Trade.ExitScreenshot)
                ||
                !string.IsNullOrEmpty(Trade.ExtraScreenshot1)
                ||
                !string.IsNullOrEmpty(Trade.ExtraScreenshot2);
        }



        public List<string> GetTradeImages()
        {
            var images =
                new List<string>();


            if (Trade == null)
            {
                return images;
            }


            if (!string.IsNullOrEmpty(Trade.ChartBefore))
                images.Add(Trade.ChartBefore);


            if (!string.IsNullOrEmpty(Trade.ChartAfter))
                images.Add(Trade.ChartAfter);


            if (!string.IsNullOrEmpty(Trade.EntryScreenshot))
                images.Add(Trade.EntryScreenshot);


            if (!string.IsNullOrEmpty(Trade.ExitScreenshot))
                images.Add(Trade.ExitScreenshot);


            if (!string.IsNullOrEmpty(Trade.ExtraScreenshot1))
                images.Add(Trade.ExtraScreenshot1);


            if (!string.IsNullOrEmpty(Trade.ExtraScreenshot2))
                images.Add(Trade.ExtraScreenshot2);



            return images;
        }



        // ==========================================
        // AI REVIEW
        // ==========================================

        public string GetAIStatus()
        {
            if (Trade == null)
            {
                return "No Review";
            }


            if (Trade.AIReviewed)
            {
                return "Completed";
            }


            return "Pending";
        }



        // ==========================================
        // END
        // ==========================================
    }
}