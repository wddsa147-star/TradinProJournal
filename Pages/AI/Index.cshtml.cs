using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TradinProJournal.Data;
using TradinProJournal.Models;
using TradinProJournal.Services;

namespace TradinProJournal.Pages.AI
{
    [Authorize]
    public class IndexModel : PageModel
    {

        private readonly ApplicationDbContext _context;

        private readonly UserManager<IdentityUser> _userManager;

        private readonly AIService _aiService;



        public IndexModel(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            AIService aiService)
        {

            _context = context;

            _userManager = userManager;

            _aiService = aiService;

        }





        // ==========================================
        // TRADE LIST
        // ==========================================


        public List<Trade> Trades { get; set; }
            = new();




        public int SelectedTradeId { get; set; }




        // ==========================================
        // AI REVIEW RESULT
        // ==========================================


        public AIReview? Review { get; set; }





        // ==========================================
        // PAGE LOAD
        // ==========================================


        public async Task OnGetAsync()
        {

            await LoadTradesAsync();

        }





        // ==========================================
        // LOAD USER TRADES
        // ==========================================


        private async Task LoadTradesAsync()
        {

            var userId =
                _userManager.GetUserId(User);



            Trades =
                await _context.Trades
                .Where(t =>
                    t.UserId == userId &&
                    !t.IsDeleted)
                .OrderByDescending(t =>
                    t.EntryDate)
                .ToListAsync();

        }
        // ==========================================
        // GENERATE AI REVIEW
        // ==========================================

        public async Task<IActionResult> OnPostAnalyzeAsync(
            int SelectedTradeId)
        {

            var userId =
                _userManager.GetUserId(User);



            var trade =
                await _context.Trades
                .FirstOrDefaultAsync(t =>
                    t.Id == SelectedTradeId &&
                    t.UserId == userId);



            if (trade == null)
            {
                return NotFound();
            }





            // Generate Review

            var review =
                _aiService.AnalyzeTrade(
                    trade);





            // Additional AI Feedback

            review.MistakesFound =
                _aiService
                .DetectMistakes(
                    trade);



            review.ImprovementSuggestions =
                _aiService
                .GenerateSuggestions(
                    trade);



            review.ActionPlan =
                _aiService
                .CreateActionPlan(
                    trade);





            // Save

            _context.AIReviews
                .Add(review);



            await _context.SaveChangesAsync();





            TempData["Success"] =
                "AI Trade Review Generated Successfully";



            return RedirectToPage(
                new
                {
                    id = review.Id
                });

        }





        // ==========================================
        // LOAD EXISTING REVIEW
        // ==========================================

        public async Task LoadReviewAsync(
            int id)
        {

            var userId =
                _userManager.GetUserId(User);



            Review =
                await _context.AIReviews
                .Include(r =>
                    r.Trade)
                .FirstOrDefaultAsync(r =>
                    r.Id == id &&
                    r.UserId == userId);

        }
        // ==========================================
        // SCORE BADGE
        // ==========================================

        public string GetScoreBadge(
            int score)
        {

            if(score >= 80)
            {
                return "success";
            }



            if(score >= 50)
            {
                return "warning";
            }



            return "danger";

        }





        // ==========================================
        // SCORE TEXT
        // ==========================================

        public string GetScoreText(
            int score)
        {

            if(score >= 90)
            {
                return "Excellent";
            }



            if(score >= 75)
            {
                return "Good";
            }



            if(score >= 50)
            {
                return "Average";
            }



            return "Needs Improvement";

        }





        // ==========================================
        // REVIEW STATUS
        // ==========================================

        public string GetReviewStatus(
            bool reviewed)
        {

            return reviewed
                ? "Completed"
                : "Pending";

        }





        // ==========================================
        // DATE FORMAT
        // ==========================================

        public string FormatDate(
            DateTime? date)
        {

            if(date == null)
            {
                return "-";
            }



            return date.Value
                .ToString(
                    "yyyy-MM-dd HH:mm");

        }





        // ==========================================
        // NULL SAFE TEXT
        // ==========================================

        public string DisplayText(
            string? text)
        {

            if(string.IsNullOrEmpty(text))
            {
                return "No data available";
            }



            return text;

        }





        // ==========================================
        // PAGE LOAD REVIEW
        // ==========================================

        public async Task<IActionResult>
            OnGetReviewAsync(int id)
        {

            await LoadTradesAsync();


            await LoadReviewAsync(id);



            if(Review == null)
            {
                return NotFound();
            }



            return Page();

        }
        // ==========================================
        // AI SCORE SUMMARY
        // ==========================================

        public int GetOverallScore()
        {

            if(Review == null)
            {
                return 0;
            }



            return (int)Math.Round(
                (
                    Review.TradingScore +
                    Review.RiskScore +
                    Review.PsychologyScore +
                    Review.StrategyScore
                ) / 4.0);

        }





        // ==========================================
        // SCORE MESSAGE
        // ==========================================

        public string GetScoreMessage()
        {

            int score =
                GetOverallScore();



            if(score >= 85)
            {
                return
                "Excellent trading discipline. Keep following your system.";
            }



            if(score >= 70)
            {
                return
                "Good performance. Focus on consistency.";
            }



            if(score >= 50)
            {
                return
                "Average performance. Review your mistakes and improve.";
            }



            return
            "High improvement needed. Focus on risk and psychology.";

        }





        // ==========================================
        // FINAL CLOSE
        // ==========================================

    }
}