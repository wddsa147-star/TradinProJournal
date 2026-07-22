using System;
using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.ViewModels.Dashboard;

namespace TradinProJournal.Core.Interfaces.Services
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetDashboardDataAsync(string userId, CancellationToken cancellationToken = default);

        Task<DashboardViewModel> GetDashboardDataByPeriodAsync(string userId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    }
}