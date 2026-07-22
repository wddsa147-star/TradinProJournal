using System;
using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.ViewModels.Analytics;

namespace TradinProJournal.Core.Interfaces.Services
{
    public interface IAnalyticsService
    {
        Task<PerformanceAnalyticsViewModel> GetPerformanceAnalyticsAsync(string userId, CancellationToken cancellationToken = default);

        Task<PerformanceAnalyticsViewModel> GetPerformanceAnalyticsByPeriodAsync(string userId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    }
}