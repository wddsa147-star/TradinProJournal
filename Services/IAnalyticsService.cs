using System.Collections.Generic;
using System.Threading.Tasks;
using TradinProJournal.Models;

namespace TradinProJournal.Services
{
    public interface IAnalyticsService
    {
        DashboardMetrics CalculateMetrics(IEnumerable<Trade> trades);
        List<EquityPoint> GetEquityCurve(IEnumerable<Trade> trades);
        List<DailyCalendarSummary> GetCalendarSummaries(IEnumerable<Trade> trades);
        
        Task<Dictionary<string, decimal>> GetPerformanceByStrategyAsync(IEnumerable<Trade> trades);
        Task<Dictionary<string, decimal>> GetPerformanceByPairAsync(IEnumerable<Trade> trades);
        Task<Dictionary<string, decimal>> GetPerformanceBySessionAsync(IEnumerable<Trade> trades);
    }
}