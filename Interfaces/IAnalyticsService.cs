using System;
using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.ViewModels.Analytics;

namespace TradinProJournal.Core.Interfaces
{
    public interface IAnalyticsService
    {
        Task<PerformanceAnalyticsViewModel> GetPerformanceAnalyticsAsync(
            string userId, 
            DateTime? startDate = null, 
            DateTime? endDate = null, 
            CancellationToken cancellationToken = default);

        Task<DrawdownViewModel> GetDrawdownAnalysisAsync(
            string userId, 
            DateTime? startDate = null, 
            DateTime? endDate = null, 
            CancellationToken cancellationToken = default);
    }
}