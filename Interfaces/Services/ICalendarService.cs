using System;
using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.ViewModels.Calendar;

namespace TradinProJournal.Core.Interfaces.Services
{
    public interface ICalendarService
    {
        Task<CalendarMonthViewModel> GetCalendarMonthAsync(int year, int month, string userId, CancellationToken cancellationToken = default);

        Task<CalendarDayViewModel?> GetCalendarDayDetailsAsync(DateTime date, string userId, CancellationToken cancellationToken = default);
    }
}