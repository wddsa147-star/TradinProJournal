namespace TradinProJournal.Core.ViewModels.Dashboard
{
    public class DashboardMetricsViewModel
    {
        public decimal TotalNetProfitLoss { get; set; }
        public decimal WinRatePercentage { get; set; }
        public int TotalTradesCount { get; set; }
        public int WinningTradesCount { get; set; }
        public int LosingTradesCount { get; set; }
        public decimal ProfitFactor { get; set; }
        public decimal LargestWin { get; set; }
        public decimal LargestLoss { get; set; }
        public decimal AverageWin { get; set; }
        public decimal AverageLoss { get; set; }
    }
}