namespace TradinProJournal.Models
{
    public class DashboardMetrics
    {
        public decimal TotalPnL { get; set; }
        public decimal TotalNetPnL => TotalPnL;
        public decimal NetProfit => TotalPnL;
        public decimal GrossProfit { get; set; }
        public decimal GrossLoss { get; set; }
        public int TotalTrades { get; set; }
        public int WinningTrades { get; set; }
        public int LosingTrades { get; set; }
        public decimal WinRate { get; set; }
        public decimal ProfitFactor { get; set; }
        public decimal AverageRR { get; set; }
        public double AverageHoldingTimeMinutes { get; set; }
        public decimal LargestWin { get; set; }
        public decimal LargestLoss { get; set; }
        public int CurrentStreak { get; set; }
        public decimal MonthlyTargetProgressPercentage { get; set; }
    }
}
