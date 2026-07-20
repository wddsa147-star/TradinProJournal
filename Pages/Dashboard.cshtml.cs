using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

using TradinProJournal.Data;
using TradinProJournal.Models;


namespace TradinProJournal.Pages
{
    public class DashboardModel : PageModel
    {

        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;


        public DashboardModel(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }



        // ============================
        // FILTER
        // ============================

        public string Filter { get; set; } = "all";



        // ============================
        // STATS
        // ============================

        public decimal TotalProfit { get; set; }

        public decimal TotalLoss { get; set; }

        public decimal NetProfit { get; set; }


        public int TotalTrades { get; set; }

        public int TodayTrades { get; set; }

        public int ThisMonthTrades { get; set; }


        public int WinningTrades { get; set; }

        public int LosingTrades { get; set; }



        public double WinRate { get; set; }


        public decimal AverageWin { get; set; }

        public decimal AverageLoss { get; set; }

        public decimal AverageProfit { get; set; }


        public decimal ProfitFactor { get; set; }

        public decimal AverageRR { get; set; }




        // ============================
        // BEST / WORST
        // ============================


        public Trade? BestTrade { get; set; }

        public Trade? WorstTrade { get; set; }


        public string BestPair { get; set; } = "N/A";

        public string WorstPair { get; set; } = "N/A";




        // ============================
        // TABLE DATA
        // ============================


        public List<Trade> TopWinners { get; set; } = new();

        public List<Trade> TopLosers { get; set; } = new();

        public List<Trade> RecentTrades { get; set; } = new();





        // ============================
        // CHART DATA
        // ============================


        public List<string> MonthLabels { get; set; } = new();

        public List<decimal> MonthProfits { get; set; } = new();


        public List<string> EquityLabels { get; set; } = new();

        public List<decimal> EquityData { get; set; } = new();


        public List<string> PairLabels { get; set; } = new();

        public List<decimal> PairProfits { get; set; } = new();


        public List<string> DailyLabels { get; set; } = new();

        public List<decimal> DailyProfits { get; set; } = new();


        public List<int> WinLossData { get; set; } = new();






        // ============================
        // GET
        // ============================


        public async Task OnGetAsync(string? filter)
        {

            Filter =
                string.IsNullOrWhiteSpace(filter)
                ?
                "all"
                :
                filter;



            var user =
                await _userManager.GetUserAsync(User);



            if(user == null)
            {
                return;
            }




            var query =
                _context.Trades
                .Where(t =>
                    t.UserId == user.Id &&
                    !t.IsDeleted)
                .AsQueryable();





            var now =
                DateTime.Now;



            switch(Filter.ToLower())
            {

                case "today":

                    query =
                        query.Where(t =>
                            t.EntryDate.Date ==
                            now.Date);

                    break;



                case "month":

                    var monthStart =
                        new DateTime(
                            now.Year,
                            now.Month,
                            1);


                    query =
                        query.Where(t =>
                            t.EntryDate >= monthStart);

                    break;



                case "year":

                    var yearStart =
                        new DateTime(
                            now.Year,
                            1,
                            1);


                    query =
                        query.Where(t =>
                            t.EntryDate >= yearStart);

                    break;

            }




            var trades =
                await query
                .OrderByDescending(t =>
                    t.EntryDate)
                .ToListAsync();





            // ============================
            // COUNTS
            // ============================


            TotalTrades =
                trades.Count;



            TodayTrades =
                trades.Count(t =>
                    t.EntryDate.Date ==
                    now.Date);



            ThisMonthTrades =
                trades.Count(t =>
                    t.EntryDate.Month ==
                    now.Month &&
                    t.EntryDate.Year ==
                    now.Year);



            WinningTrades =
                trades.Count(t =>
                    t.NetProfitLoss > 0);



            LosingTrades =
                trades.Count(t =>
                    t.NetProfitLoss < 0);



            TotalProfit =
                trades
                .Where(t =>
                    t.NetProfitLoss > 0)
                .Sum(t =>
                    t.NetProfitLoss);



            TotalLoss =
                Math.Abs(
                    trades
                    .Where(t =>
                        t.NetProfitLoss < 0)
                    .Sum(t =>
                        t.NetProfitLoss));



            NetProfit =
                trades.Sum(t =>
                    t.NetProfitLoss);



            WinRate =
                TotalTrades > 0
                ?
                (double)WinningTrades /
                TotalTrades * 100
                :
                0;            // ============================
            // AVERAGES
            // ============================


            AverageWin =
                WinningTrades > 0
                ?
                TotalProfit / WinningTrades
                :
                0;



            AverageLoss =
                LosingTrades > 0
                ?
                TotalLoss / LosingTrades
                :
                0;



            AverageProfit =
                TotalTrades > 0
                ?
                NetProfit / TotalTrades
                :
                0;





            // ============================
            // PROFIT FACTOR
            // ============================


            ProfitFactor =
                TotalLoss > 0
                ?
                TotalProfit / TotalLoss
                :
                0;





            // ============================
            // AVERAGE RR
            // ============================


            AverageRR =
                trades.Count > 0
                ?
                trades
                .Average(t =>
                    t.RMultiple)
                :
                0;






            // ============================
            // BEST / WORST TRADE
            // ============================


            BestTrade =
                trades
                .OrderByDescending(t =>
                    t.NetProfitLoss)
                .FirstOrDefault();



            WorstTrade =
                trades
                .OrderBy(t =>
                    t.NetProfitLoss)
                .FirstOrDefault();







            // ============================
            // PAIR ANALYSIS
            // ============================


            var pairStats =
                trades
                .Where(t =>
                    !string.IsNullOrEmpty(t.Pair))
                .GroupBy(t =>
                    t.Pair!)
                .Select(g => new
                {
                    Pair = g.Key,

                    Profit =
                        g.Sum(x =>
                            x.NetProfitLoss)
                })
                .ToList();



            if(pairStats.Any())
            {

                BestPair =
                    pairStats
                    .OrderByDescending(x =>
                        x.Profit)
                    .First()
                    .Pair;



                WorstPair =
                    pairStats
                    .OrderBy(x =>
                        x.Profit)
                    .First()
                    .Pair;

            }







            // ============================
            // TOP WINNERS
            // ============================


            TopWinners =
                trades
                .Where(t =>
                    t.NetProfitLoss > 0)
                .OrderByDescending(t =>
                    t.NetProfitLoss)
                .Take(5)
                .ToList();







            // ============================
            // TOP LOSERS
            // ============================


            TopLosers =
                trades
                .Where(t =>
                    t.NetProfitLoss < 0)
                .OrderBy(t =>
                    t.NetProfitLoss)
                .Take(5)
                .ToList();







            // ============================
            // RECENT
            // ============================


            RecentTrades =
                trades
                .Take(5)
                .ToList();







            // ============================
            // MONTH CHART
            // ============================


            var monthly =
                trades
                .GroupBy(t =>
                    new
                    {
                        t.EntryDate.Year,
                        t.EntryDate.Month
                    })
                .OrderBy(x =>
                    x.Key.Year)
                .ThenBy(x =>
                    x.Key.Month)
                .ToList();



            MonthLabels =
                monthly
                .Select(x =>
                    $"{x.Key.Month}/{x.Key.Year}")
                .ToList();



            MonthProfits =
                monthly
                .Select(x =>
                    x.Sum(t =>
                        t.NetProfitLoss))
                .ToList();







            // ============================
            // EQUITY CURVE
            // ============================


            decimal balance = 0;


            foreach(var trade in trades.OrderBy(t=>t.EntryDate))
            {

                EquityLabels.Add(
                    trade.EntryDate.ToString("MM/dd"));


                balance +=
                    trade.NetProfitLoss;


                EquityData.Add(balance);

            }







            // ============================
            // PAIR CHART
            // ============================


            PairLabels =
                pairStats
                .Select(x =>
                    x.Pair)
                .ToList();



            PairProfits =
                pairStats
                .Select(x =>
                    x.Profit)
                .ToList();







            // ============================
            // DAILY CHART
            // ============================


            var daily =
                trades
                .GroupBy(t =>
                    t.EntryDate.Date)
                .OrderBy(x =>
                    x.Key)
                .ToList();



            DailyLabels =
                daily
                .Select(x =>
                    x.Key.ToString("MM/dd"))
                .ToList();



            DailyProfits =
                daily
                .Select(x =>
                    x.Sum(t =>
                        t.NetProfitLoss))
                .ToList();







            // ============================
            // WIN LOSS CHART
            // ============================


            WinLossData =
                new List<int>
                {
                    WinningTrades,
                    LosingTrades
                };

        }

    }
}