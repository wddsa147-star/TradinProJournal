namespace TradinProJournal.Models
{
    public class CalendarDayViewModel
    {
        public DateTime Date { get; set; }
        public bool IsCurrentMonth { get; set; }
        public int TotalTrades { get; set; }
        public decimal NetPnL { get; set; }
        public decimal WinRate { get; set; }
        public decimal Drawdown { get; set; }
        public int ScreenshotCount { get; set; }
        public string? PsychologyStatus { get; set; }
        public bool HasTrades => TotalTrades > 0;
        public bool IsWinningDay => NetPnL > 0;
        public bool IsLosingDay => NetPnL < 0;
    }

    public class CalendarMonthViewModel
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public List<CalendarDayViewModel> Days { get; set; } = new();
        public decimal MonthlyNetPnL => Days.Where(x => x.IsCurrentMonth).Sum(x => x.NetPnL);
        public int TotalTrades => Days.Where(x => x.IsCurrentMonth).Sum(x => x.TotalTrades);
        public int WinningDays => Days.Count(x => x.IsCurrentMonth && x.IsWinningDay);
        public int LosingDays => Days.Count(x => x.IsCurrentMonth && x.IsLosingDay);
        public decimal BestDay => Days.Where(x => x.IsCurrentMonth).Select(x => x.NetPnL).DefaultIfEmpty().Max();
        public decimal WorstDay => Days.Where(x => x.IsCurrentMonth).Select(x => x.NetPnL).DefaultIfEmpty().Min();
    }
}