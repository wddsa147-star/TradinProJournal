using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TradinProJournal.Data;
using TradinProJournal.Models;
using System.Text;

namespace TradinProJournal.Pages.Reports
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;


        public IndexModel(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }



        // ==========================================
        // REPORT SUMMARY
        // ==========================================

        public int TotalTrades { get; set; }

        public int WinningTrades { get; set; }

        public int LosingTrades { get; set; }


        public decimal TotalProfitLoss { get; set; }

        public decimal WinRate { get; set; }

        public decimal ProfitFactor { get; set; }


        public decimal AverageProfit { get; set; }

        public decimal AverageLoss { get; set; }



        // ==========================================
        // DATE FILTER
        // ==========================================

        public DateTime FromDate { get; set; }

            = DateTime.Now
            .AddMonths(-1);



        public DateTime ToDate { get; set; }

            = DateTime.Now;



        // ==========================================
        // PAGE LOAD
        // ==========================================

        public async Task OnGetAsync()
        {
            await LoadReportDataAsync();
        }



        // ==========================================
        // LOAD REPORT DATA
        // ==========================================

        private async Task LoadReportDataAsync()
        {

            var userId =
                _userManager.GetUserId(User);



            var trades =
                await _context.Trades
                .AsNoTracking()
                .Where(t =>
                    t.UserId == userId &&
                    !t.IsDeleted &&
                    t.EntryDate >= FromDate &&
                    t.EntryDate <= ToDate)
                .ToListAsync();



            if (!trades.Any())
            {
                return;
            }



            TotalTrades =
                trades.Count;



            WinningTrades =
                trades.Count(t =>
                    t.NetProfitLoss > 0);



            LosingTrades =
                trades.Count(t =>
                    t.NetProfitLoss < 0);



            TotalProfitLoss =
                Math.Round(
                    trades.Sum(t =>
                        t.NetProfitLoss),
                    2);



            WinRate =
                Math.Round(
                    ((decimal)WinningTrades /
                    TotalTrades) * 100,
                    2);

            // ==========================================
            // PROFIT CALCULATIONS
            // ==========================================


            decimal grossProfit =
                trades
                .Where(t =>
                    t.NetProfitLoss > 0)
                .Sum(t =>
                    t.NetProfitLoss);



            decimal grossLoss =
                trades
                .Where(t =>
                    t.NetProfitLoss < 0)
                .Sum(t =>
                    Math.Abs(
                        t.NetProfitLoss));



            if (grossLoss > 0)
            {
                ProfitFactor =
                    Math.Round(
                        grossProfit /
                        grossLoss,
                        2);
            }



            if (WinningTrades > 0)
            {
                AverageProfit =
                    Math.Round(
                        grossProfit /
                        WinningTrades,
                        2);
            }



            if (LosingTrades > 0)
            {
                AverageLoss =
                    Math.Round(
                        grossLoss /
                        LosingTrades,
                        2);
            }

        }





        // ==========================================
        // GET FILTERED TRADES
        // ==========================================

        private async Task<List<Trade>> GetReportTradesAsync()
        {

            var userId =
                _userManager.GetUserId(User);



            return await _context.Trades
                .AsNoTracking()
                .Where(t =>
                    t.UserId == userId &&
                    !t.IsDeleted &&
                    t.EntryDate >= FromDate &&
                    t.EntryDate <= ToDate)
                .OrderByDescending(t =>
                    t.EntryDate)
                .ToListAsync();

        }





        // ==========================================
        // CSV EXPORT
        // ==========================================

        public async Task<IActionResult> OnGetExportCsvAsync()
        {

            var trades =
                await GetReportTradesAsync();



            var csv =
                new StringBuilder();



            csv.AppendLine(
                "Date,Symbol,Strategy,Entry,Exit,P/L,Result");



            foreach(var trade in trades)
            {

                csv.AppendLine(
                    $"{trade.EntryDate}," +
                    $"{trade.Symbol}," +
                    $"{trade.Strategy}," +
                    $"{trade.EntryPrice}," +
                    $"{trade.ExitPrice}," +
                    $"{trade.NetProfitLoss}," +
                    $"{trade.Result}");

            }



            return File(
                System.Text.Encoding.UTF8.GetBytes(
                    csv.ToString()),
                "text/csv",
                "TradingReport.csv");

        }
        // ==========================================
        // EXCEL EXPORT
        // ==========================================

        public async Task<IActionResult> OnGetExportExcelAsync()
        {

            var trades =
                await GetReportTradesAsync();



            using var workbook =
                new ClosedXML.Excel.XLWorkbook();



            var sheet =
                workbook.Worksheets
                .Add("Trade Report");



            sheet.Cell(1,1)
                .Value = "Date";


            sheet.Cell(1,2)
                .Value = "Symbol";


            sheet.Cell(1,3)
                .Value = "Strategy";


            sheet.Cell(1,4)
                .Value = "Entry";


            sheet.Cell(1,5)
                .Value = "Exit";


            sheet.Cell(1,6)
                .Value = "P/L";


            sheet.Cell(1,7)
                .Value = "Result";



            int row = 2;



            foreach(var trade in trades)
            {

                sheet.Cell(row,1)
                    .Value =
                    trade.EntryDate;


                sheet.Cell(row,2)
                    .Value =
                    trade.Symbol;


                sheet.Cell(row,3)
                    .Value =
                    trade.Strategy;


                sheet.Cell(row,4)
                    .Value =
                    trade.EntryPrice;


                sheet.Cell(row,5)
                    .Value =
                    trade.ExitPrice;


                sheet.Cell(row,6)
                    .Value =
                    trade.NetProfitLoss;


                sheet.Cell(row,7)
                    .Value =
                    trade.Result;


                row++;

            }



            using var stream =
                new MemoryStream();



            workbook.SaveAs(stream);



            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "TradingReport.xlsx");

        }





        // ==========================================
        // PRINT REPORT
        // ==========================================

        public IActionResult OnGetPrint()
        {
            return RedirectToPage();
        }





        // ==========================================
        // REPORT PROFIT COLOR
        // ==========================================

        public string GetProfitClass(
            decimal value)
        {

            if(value > 0)
            {
                return "text-success";
            }


            if(value < 0)
            {
                return "text-danger";
            }


            return "text-secondary";

        }





        // ==========================================
        // REPORT STATUS
        // ==========================================

        public string GetResultBadge(
            string result)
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
        // WEEKLY PERFORMANCE SUMMARY
        // ==========================================

        public class WeeklyReport
        {
            public string Week { get; set; } = string.Empty;

            public int Trades { get; set; }

            public decimal ProfitLoss { get; set; }

            public decimal WinRate { get; set; }
        }



        public List<WeeklyReport> WeeklyReports { get; set; }
            = new();



        public async Task LoadWeeklyReportAsync()
        {

            var userId =
                _userManager.GetUserId(User);



            var trades =
                await _context.Trades
                .AsNoTracking()
                .Where(t =>
                    t.UserId == userId &&
                    !t.IsDeleted)
                .ToListAsync();



            var weeks =
                trades
                .GroupBy(t =>
                    System.Globalization
                    .CultureInfo
                    .CurrentCulture
                    .Calendar
                    .GetWeekOfYear(
                        t.EntryDate,
                        System.Globalization
                        .CalendarWeekRule
                        .FirstFourDayWeek,
                        DayOfWeek.Monday));



            foreach(var week in weeks)
            {

                int total =
                    week.Count();



                int wins =
                    week.Count(t =>
                        t.NetProfitLoss > 0);



                WeeklyReports.Add(
                    new WeeklyReport
                    {

                        Week =
                            "Week " +
                            week.Key,


                        Trades =
                            total,


                        ProfitLoss =
                            Math.Round(
                                week.Sum(t =>
                                    t.NetProfitLoss),
                                2),


                        WinRate =
                            total > 0
                            ?
                            Math.Round(
                            ((decimal)wins / total)
                            * 100,
                            2)
                            :
                            0

                    });

            }

        }





        // ==========================================
        // REPORT TITLE
        // ==========================================

        public string GetReportTitle()
        {

            return
                $"Trading Report " +
                $"{FromDate:yyyy-MM-dd} " +
                $"to " +
                $"{ToDate:yyyy-MM-dd}";

        }





        // ==========================================
        // SAFE DECIMAL FORMAT
        // ==========================================

        public string FormatAmount(
            decimal value)
        {

            return value
                .ToString("N2");

        }





        // ==========================================
        // FINAL CLOSE
        // ==========================================

    }
}