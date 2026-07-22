using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.ViewModels.Calendar;

namespace TradinProJournal.Core.Interfaces
{
    public interface ICalendarService
    {
        Task<IEnumerable<CalendarDayViewModel>> GetCalendarDataAsync(
            string userId, 
            int year, 
            int month, 
            CancellationToken cancellationToken = default);

        Task<IEnumerable<CalendarDayViewModel>> GetCalendarRangeAsync(
            string userId, 
            DateTime startDate, 
            DateTime endDate, 
            CancellationToken cancellationToken = default);
    }
}