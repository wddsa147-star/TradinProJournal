using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

using TradinProJournal.Data;
using TradinProJournal.Models;


namespace TradinProJournal.Pages.Trades
{
    public class TradeHistoryModel : PageModel
    {

        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;


        public TradeHistoryModel(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }



        // ==============================
        // DATA
        // ==============================

        public List<Trade> Trades { get; set; } = new();



        // ==============================
        // FILTERS
        // ==============================

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }


        [BindProperty(SupportsGet = true)]
        public string? StrategyFilter { get; set; }


        [BindProperty(SupportsGet = true)]
        public string? MarketFilter { get; set; }


        [BindProperty(SupportsGet = true)]
        public string? SymbolFilter { get; set; }


        [BindProperty(SupportsGet = true)]
        public string? ResultFilter { get; set; }


        [BindProperty(SupportsGet = true)]
        public DateTime? FromDate { get; set; }


        [BindProperty(SupportsGet = true)]
        public DateTime? ToDate { get; set; }


        [BindProperty(SupportsGet = true)]
        public bool FavoriteOnly { get; set; }



        // ==============================
        // DROPDOWN DATA
        // ==============================

        public List<string> AvailableSymbols { get; set; } = new();

        public List<string> AvailableStrategies { get; set; } = new();

        public List<string> AvailableMarkets { get; set; } = new();



        // ==============================
        // PAGINATION
        // ==============================

        public int PageSize { get; set; } = 20;

        public int TotalPages { get; set; }


        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;



        // ==============================
        // STATISTICS
        // ==============================

        public int TotalTrades { get; set; }

        public int WinningTrades { get; set; }

        public int LosingTrades { get; set; }

        public decimal TotalProfitLoss { get; set; }

        public decimal AverageProfit { get; set; }

        public decimal ProfitFactor { get; set; }

        public double WinRate { get; set; }



        // ==============================
        // GET
        // ==============================

        public async Task<IActionResult> OnGetAsync()
        {

            var user =
                await _userManager.GetUserAsync(User);


            if(user == null)
            {
                return Challenge();
            }



            await LoadFilterDataAsync(user.Id);


            await LoadTradesAsync(user.Id);



            return Page();

        }




        // ==============================
        // LOAD TRADES
        // ==============================

        private async Task LoadTradesAsync(string userId)
        {


            var query =
                _context.Trades
                .Where(t =>
                    t.UserId == userId &&
                    !t.IsDeleted)
                .AsQueryable();





            // SEARCH

            if(!string.IsNullOrWhiteSpace(SearchTerm))
            {

                query =
                    query.Where(t =>
                        (t.Symbol != null &&
                         t.Symbol.Contains(SearchTerm)) ||

                        (t.Strategy != null &&
                         t.Strategy.Contains(SearchTerm)) ||

                        (t.Notes != null &&
                         t.Notes.Contains(SearchTerm)));

            }





            // SYMBOL

            if(!string.IsNullOrWhiteSpace(SymbolFilter))
            {

                query =
                    query.Where(t =>
                        t.Symbol == SymbolFilter);

            }




            // STRATEGY

            if(!string.IsNullOrWhiteSpace(StrategyFilter))
            {

                query =
                    query.Where(t =>
                        t.Strategy == StrategyFilter);

            }




            // MARKET

            if(!string.IsNullOrWhiteSpace(MarketFilter))
            {

                query =
                    query.Where(t =>
                        t.Market == MarketFilter);

            }




            // RESULT

            if(!string.IsNullOrWhiteSpace(ResultFilter))
            {

                query =
                    query.Where(t =>
                        t.Result == ResultFilter);

            }




            // DATE

            if(FromDate.HasValue)
            {

                query =
                    query.Where(t =>
                        t.EntryDate >= FromDate.Value);

            }



            if(ToDate.HasValue)
            {

                query =
                    query.Where(t =>
                        t.EntryDate <= ToDate.Value);

            }





            // FAVORITE

            if(FavoriteOnly)
            {

                query =
                    query.Where(t =>
                        t.IsFavorite);

            }





            var totalCount =
                await query.CountAsync();



            TotalPages =
                (int)Math.Ceiling(
                    totalCount /
                    (double)PageSize);



            if(PageNumber < 1)
            {
                PageNumber = 1;
            }





            Trades =
                await query
                .OrderByDescending(t =>
                    t.EntryDate)
                .Skip(
                    (PageNumber - 1)
                    *
                    PageSize)
                .Take(PageSize)
                .ToListAsync();



            CalculateStatistics();

        }





        // ==============================
        // FILTER DATA
        // ==============================

        private async Task LoadFilterDataAsync(string userId)
        {

            AvailableSymbols =
                await _context.Trades
                .Where(t =>
                    t.UserId == userId &&
                    !t.IsDeleted)
                .Select(t => t.Symbol)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();



            AvailableStrategies =
                await _context.Trades
                .Where(t =>
                    t.UserId == userId &&
                    !t.IsDeleted)
                .Where(t => t.Strategy != null)
                .Select(t => t.Strategy!)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();



            AvailableMarkets =
                await _context.Trades
                .Where(t =>
                    t.UserId == userId &&
                    !t.IsDeleted)
                .Select(t => t.Market)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

        }





        // ==============================
        // STATISTICS
        // ==============================

        private void CalculateStatistics()
        {

            TotalTrades =
                Trades.Count;


            WinningTrades =
                Trades.Count(t =>
                    t.NetProfitLoss > 0);



            LosingTrades =
                Trades.Count(t =>
                    t.NetProfitLoss < 0);



            TotalProfitLoss =
                Trades.Sum(t =>
                    t.NetProfitLoss);



            AverageProfit =
                TotalTrades > 0
                ?
                TotalProfitLoss / TotalTrades
                :
                0;



            decimal profit =
                Trades
                .Where(t =>
                    t.NetProfitLoss > 0)
                .Sum(t =>
                    t.NetProfitLoss);



            decimal loss =
                Math.Abs(
                Trades
                .Where(t =>
                    t.NetProfitLoss < 0)
                .Sum(t =>
                    t.NetProfitLoss));



            ProfitFactor =
                loss > 0
                ?
                profit / loss
                :
                0;



            WinRate =
                TotalTrades > 0
                ?
                (double)WinningTrades /
                TotalTrades *
                100
                :
                0;

        }




        // ==============================
        // HELPERS
        // ==============================

        public string FormatCurrency(decimal value)
        {
            return value.ToString("N2");
        }




        public string GetProfitClass(decimal value)
        {

            if(value > 0)
                return "profit";


            if(value < 0)
                return "loss";


            return "neutral";

        }




        public string GetResultBadge(string? result)
        {

            return result?.ToLower() switch
            {

                "win" =>
                    "badge-success",

                "loss" =>
                    "badge-danger",

                "breakeven" =>
                    "badge-warning",

                _ =>
                    "badge-secondary"

            };

        }

    }
}