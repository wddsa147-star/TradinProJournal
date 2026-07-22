using System;
using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.Enums;
using TradinProJournal.Core.ViewModels.Reports;

namespace TradinProJournal.Core.Interfaces
{
    public interface IReportService
    {
        Task<PeriodicReportViewModel> GetPeriodicReportAsync(
            string userId, 
            ReportPeriodType periodType, 
            DateTime startDate, 
            DateTime endDate, 
            CancellationToken cancellationToken = default);

        Task<PeriodicReportViewModel> GetPerformanceReportAsync(
            string userId, 
            DateTime startDate, 
            DateTime endDate, 
            CancellationToken cancellationToken = default);

        Task<PeriodicReportViewModel> GetPsychologyReportAsync(
            string userId, 
            DateTime startDate, 
            DateTime endDate, 
            CancellationToken cancellationToken = default);

        Task<PeriodicReportViewModel> GetStrategyReportAsync(
            string userId, 
            int strategyId, 
            DateTime startDate, 
            DateTime endDate, 
            CancellationToken cancellationToken = default);

        Task<PeriodicReportViewModel> GetMarketReportAsync(
            string userId, 
            string market, 
            DateTime startDate, 
            DateTime endDate, 
            CancellationToken cancellationToken = default);
    }
}