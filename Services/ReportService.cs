using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TradinProJournal.Data;
using TradinProJournal.Models;

namespace TradinProJournal.Services
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _context;
        private readonly IAnalyticsService _analyticsService;

        public ReportService(ApplicationDbContext context, IAnalyticsService analyticsService)
        {
            _context = context;
            _analyticsService = analyticsService;
        }

        public async Task<ReportPeriodSummary> GetPerformanceReportAsync(string userId, DateTime startDate, DateTime endDate)
        {
            var trades = await _context.Trades
                .Where(t => t.UserId == userId && t.EntryDate >= startDate && t.EntryDate <= endDate && t.TradeStatus == TradeStatus.Closed)
                .OrderBy(t => t.EntryDate)
                .ToListAsync();

            return BuildPeriodSummary($"{startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}", startDate, endDate, trades);
        }

        public async Task<List<ReportPeriodSummary>> GetDailyReportsAsync(string userId, DateTime startDate, DateTime endDate)
        {
            var trades = await _context.Trades
                .Where(t => t.UserId == userId && t.EntryDate >= startDate && t.EntryDate <= endDate && t.TradeStatus == TradeStatus.Closed)
                .OrderBy(t => t.EntryDate)
                .ToListAsync();

            return trades
                .GroupBy(t => t.EntryDate.Date)
                .Select(g => BuildPeriodSummary(g.Key.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), g.Key, g.Key.AddDays(1).AddTicks(-1), g.ToList()))
                .OrderByDescending(r => r.StartDate)
                .ToList();
        }

        public async Task<List<ReportPeriodSummary>> GetWeeklyReportsAsync(string userId, int year)
        {
            var startOfYear = new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var endOfYear = startOfYear.AddYears(1).AddTicks(-1);

            var trades = await _context.Trades
                .Where(t => t.UserId == userId && t.EntryDate >= startOfYear && t.EntryDate <= endOfYear && t.TradeStatus == TradeStatus.Closed)
                .OrderBy(t => t.EntryDate)
                .ToListAsync();

            var calendar = CultureInfo.InvariantCulture.Calendar;

            return trades
                .GroupBy(t => calendar.GetWeekOfYear(t.EntryDate, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday))
                .Select(g =>
                {
                    var weekTrades = g.ToList();
                    var minDate = weekTrades.Min(t => t.EntryDate);
                    var maxDate = weekTrades.Max(t => t.EntryDate);
                    return BuildPeriodSummary($"Week {g.Key}, {year}", minDate, maxDate, weekTrades);
                })
                .OrderByDescending(r => r.StartDate)
                .ToList();
        }

        public async Task<List<ReportPeriodSummary>> GetMonthlyReportsAsync(string userId, int year)
        {
            var startOfYear = new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var endOfYear = startOfYear.AddYears(1).AddTicks(-1);

            var trades = await _context.Trades
                .Where(t => t.UserId == userId && t.EntryDate >= startOfYear && t.EntryDate <= endOfYear && t.TradeStatus == TradeStatus.Closed)
                .OrderBy(t => t.EntryDate)
                .ToListAsync();

            return trades
                .GroupBy(t => t.EntryDate.Month)
                .Select(g =>
                {
                    var monthTrades = g.ToList();
                    var monthDate = new DateTime(year, g.Key, 1);
                    return BuildPeriodSummary(monthDate.ToString("MMMM yyyy", CultureInfo.InvariantCulture), monthDate, monthDate.AddMonths(1).AddTicks(-1), monthTrades);
                })
                .OrderByDescending(r => r.StartDate)
                .ToList();
        }

        public async Task<List<ReportPeriodSummary>> GetYearlyReportsAsync(string userId)
        {
            var trades = await _context.Trades
                .Where(t => t.UserId == userId && t.TradeStatus == TradeStatus.Closed)
                .OrderBy(t => t.EntryDate)
                .ToListAsync();

            return trades
                .GroupBy(t => t.EntryDate.Year)
                .Select(g =>
                {
                    var yearTrades = g.ToList();
                    var yearDate = new DateTime(g.Key, 1, 1);
                    return BuildPeriodSummary(g.Key.ToString(CultureInfo.InvariantCulture), yearDate, yearDate.AddYears(1).AddTicks(-1), yearTrades);
                })
                .OrderByDescending(r => r.StartDate)
                .ToList();
        }

        public async Task<List<PerformanceMetric>> GetStrategyReportAsync(string userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            return await _analyticsService.GetPerformanceByStrategyAsync(userId, startDate, endDate);
        }

        public async Task<List<PerformanceMetric>> GetPairReportAsync(string userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            return await _analyticsService.GetPerformanceByPairAsync(userId, startDate, endDate);
        }

        public async Task<List<PerformanceMetric>> GetSessionReportAsync(string userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            return await _analyticsService.GetPerformanceBySessionAsync(userId, startDate, endDate);
        }

        public async Task<RiskReportSummary> GetRiskReportAsync(string userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.Trades.Where(t => t.UserId == userId && t.TradeStatus == TradeStatus.Closed);

            if (startDate.HasValue) query = query.Where(t => t.EntryDate >= startDate.Value);
            if (endDate.HasValue) query = query.Where(t => t.EntryDate <= endDate.Value);

            var trades = await query.ToListAsync();
            var summary = new RiskReportSummary();

            if (!trades.Any())
            {
                return summary;
            }

            var tradesWithRisk = trades.Where(t => t.RiskPercent.HasValue && t.RiskPercent > 0).ToList();
            var tradesWithAmount = trades.Where(t => t.RiskAmount.HasValue && t.RiskAmount > 0).ToList();

            summary.TotalRiskedAmount = tradesWithAmount.Sum(t => t.RiskAmount!.Value);
            summary.AverageRiskPercent = tradesWithRisk.Any() ? Math.Round(tradesWithRisk.Average(t => t.RiskPercent!.Value), 2) : 0;
            summary.MaxRiskPercent = tradesWithRisk.Any() ? tradesWithRisk.Max(t => t.RiskPercent!.Value) : 0;
            summary.TradesExceedingRiskLimit = tradesWithRisk.Count(t => t.RiskPercent > 2.0m);

            var tradesWithR = trades.Where(t => t.RMultiple.HasValue).ToList();
            summary.AverageRMultiple = tradesWithR.Any() ? Math.Round(tradesWithR.Average(t => t.RMultiple!.Value), 2) : 0;
            summary.TotalRMultiple = tradesWithR.Any() ? Math.Round(tradesWithR.Sum(t => t.RMultiple!.Value), 2) : 0;

            // Risk brackets
            summary.RiskDistribution = new List<TradeRiskBreakdown>
            {
                BuildRiskBracket("< 1%", trades.Where(t => t.RiskPercent.HasValue && t.RiskPercent < 1.0m).ToList()),
                BuildRiskBracket("1% - 2%", trades.Where(t => t.RiskPercent.HasValue && t.RiskPercent >= 1.0m && t.RiskPercent <= 2.0m).ToList()),
                BuildRiskBracket("> 2%", trades.Where(t => t.RiskPercent.HasValue && t.RiskPercent > 2.0m).ToList()),
                BuildRiskBracket("Unspecified", trades.Where(t => !t.RiskPercent.HasValue || t.RiskPercent <= 0).ToList())
            };

            return summary;
        }

        public async Task<EmotionReportSummary> GetEmotionReportAsync(string userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.Trades.Where(t => t.UserId == userId && t.TradeStatus == TradeStatus.Closed);

            if (startDate.HasValue) query = query.Where(t => t.EntryDate >= startDate.Value);
            if (endDate.HasValue) query = query.Where(t => t.EntryDate <= endDate.Value);

            var trades = await query.ToListAsync();
            var summary = new EmotionReportSummary();

            if (!trades.Any())
            {
                return summary;
            }

            var emotionGroups = trades
                .GroupBy(t => string.IsNullOrWhiteSpace(t.EmotionBefore) ? "Unspecified" : t.EmotionBefore)
                .Select(g =>
                {
                    var list = g.ToList();
                    int total = list.Count;
                    int wins = list.Count(t => t.NetProfitLoss > 0);
                    decimal winRate = total > 0 ? Math.Round((decimal)wins / total * 100, 2) : 0;
                    decimal netPnl = list.Sum(t => t.NetProfitLoss);

                    var disciplineList = list.Where(t => t.DisciplineScore.HasValue).ToList();
                    decimal avgDiscipline = disciplineList.Any() ? Math.Round(disciplineList.Average(t => t.DisciplineScore!.Value), 1) : 0;

                    return new EmotionMetric
                    {
                        Emotion = g.Key,
                        OccurrenceCount = total,
                        WinRate = winRate,
                        NetProfitLoss = netPnl,
                        AverageDisciplineScore = avgDiscipline
                    };
                })
                .OrderByDescending(e => e.OccurrenceCount)
                .ToList();

            summary.EmotionMetrics = emotionGroups;
            summary.PrimaryEmotion = emotionGroups.FirstOrDefault()?.Emotion ?? "N/A";

            return summary;
        }

        private static ReportPeriodSummary BuildPeriodSummary(string label, DateTime start, DateTime end, List<Trade> trades)
        {
            int total = trades.Count;
            int wins = trades.Count(t => t.NetProfitLoss > 0);
            int losses = trades.Count(t => t.NetProfitLoss < 0);
            int be = trades.Count(t => t.NetProfitLoss == 0);

            decimal grossProfit = trades.Where(t => t.NetProfitLoss > 0).Sum(t => t.NetProfitLoss);
            decimal grossLoss = Math.Abs(trades.Where(t => t.NetProfitLoss < 0).Sum(t => t.NetProfitLoss));
            decimal net = trades.Sum(t => t.NetProfitLoss);
            decimal winRate = total > 0 ? Math.Round((decimal)wins / total * 100, 2) : 0;
            decimal pf = grossLoss > 0 ? Math.Round(grossProfit / grossLoss, 2) : grossProfit;

            var rrList = trades.Where(t => t.RRRatio.HasValue && t.RRRatio > 0).ToList();
            decimal avgRR = rrList.Any() ? Math.Round(rrList.Average(t => t.RRRatio!.Value), 2) : 0;

            decimal maxDd = CalculateMaxDrawdownAmount(trades);

            return new ReportPeriodSummary
            {
                PeriodLabel = label,
                StartDate = start,
                EndDate = end,
                TotalTrades = total,
                WinningTrades = wins,
                LosingTrades = losses,
                BreakEvenTrades = be,
                GrossProfit = grossProfit,
                GrossLoss = grossLoss,
                NetProfitLoss = net,
                WinRate = winRate,
                ProfitFactor = pf,
                AverageRR = avgRR,
                MaxDrawdownAmount = maxDd,
                TotalCommission = trades.Sum(t => t.Commission),
                TotalFees = trades.Sum(t => t.Fees),
                Trades = trades
            };
        }

        private static TradeRiskBreakdown BuildRiskBracket(string label, List<Trade> trades)
        {
            int total = trades.Count;
            int wins = trades.Count(t => t.NetProfitLoss > 0);
            decimal winRate = total > 0 ? Math.Round((decimal)wins / total * 100, 2) : 0;

            return new TradeRiskBreakdown
            {
                RiskBracket = label,
                TradeCount = total,
                WinRate = winRate,
                NetProfitLoss = trades.Sum(t => t.NetProfitLoss)
            };
        }

        private static decimal CalculateMaxDrawdownAmount(List<Trade> trades)
        {
            decimal peak = 0;
            decimal running = 0;
            decimal maxDd = 0;

            foreach (var trade in trades)
            {
                running += trade.NetProfitLoss;
                if (running > peak) peak = running;
                decimal dd = peak - running;
                if (dd > maxDd) maxDd = dd;
            }

            return Math.Round(maxDd, 2);
        }
    }
}