using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TradinProJournal.Models;

namespace TradinProJournal.Services
{
    public class ReportPeriodSummary
    {
        public string PeriodLabel { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalTrades { get; set; }
        public int WinningTrades { get; set; }
        public int LosingTrades { get; set; }
        public int BreakEvenTrades { get; set; }
        public decimal GrossProfit { get; set; }
        public decimal GrossLoss { get; set; }
        public decimal NetProfitLoss { get; set; }
        public decimal WinRate { get; set; }
        public decimal ProfitFactor { get; set; }
        public decimal AverageRR { get; set; }
        public decimal MaxDrawdownAmount { get; set; }
        public decimal TotalCommission { get; set; }
        public decimal TotalFees { get; set; }
        public List<Trade> Trades { get; set; } = new List<Trade>();
    }

    public class RiskReportSummary
    {
        public decimal TotalRiskedAmount { get; set; }
        public decimal AverageRiskPercent { get; set; }
        public decimal MaxRiskPercent { get; set; }
        public int TradesExceedingRiskLimit { get; set; }
        public decimal AverageRMultiple { get; set; }
        public decimal TotalRMultiple { get; set; }
        public List<TradeRiskBreakdown> RiskDistribution { get; set; } = new List<TradeRiskBreakdown>();
    }

    public class TradeRiskBreakdown
    {
        public string RiskBracket { get; set; } = string.Empty;
        public int TradeCount { get; set; }
        public decimal WinRate { get; set; }
        public decimal NetProfitLoss { get; set; }
    }

    public class EmotionReportSummary
    {
        public string PrimaryEmotion { get; set; } = string.Empty;
        public List<EmotionMetric> EmotionMetrics { get; set; } = new List<EmotionMetric>();
    }

    public class EmotionMetric
    {
        public string Emotion { get; set; } = string.Empty;
        public int OccurrenceCount { get; set; }
        public decimal WinRate { get; set; }
        public decimal NetProfitLoss { get; set; }
        public decimal AverageDisciplineScore { get; set; }
    }

    public interface IReportService
    {
        Task<ReportPeriodSummary> GetPerformanceReportAsync(string userId, DateTime startDate, DateTime endDate);

        Task<List<ReportPeriodSummary>> GetDailyReportsAsync(string userId, DateTime startDate, DateTime endDate);

        Task<List<ReportPeriodSummary>> GetWeeklyReportsAsync(string userId, int year);

        Task<List<ReportPeriodSummary>> GetMonthlyReportsAsync(string userId, int year);

        Task<List<ReportPeriodSummary>> GetYearlyReportsAsync(string userId);

        Task<List<PerformanceMetric>> GetStrategyReportAsync(string userId, DateTime? startDate = null, DateTime? endDate = null);

        Task<List<PerformanceMetric>> GetPairReportAsync(string userId, DateTime? startDate = null, DateTime? endDate = null);

        Task<List<PerformanceMetric>> GetSessionReportAsync(string userId, DateTime? startDate = null, DateTime? endDate = null);

        Task<RiskReportSummary> GetRiskReportAsync(string userId, DateTime? startDate = null, DateTime? endDate = null);

        Task<EmotionReportSummary> GetEmotionReportAsync(string userId, DateTime? startDate = null, DateTime? endDate = null);
    }
}