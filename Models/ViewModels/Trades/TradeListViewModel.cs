using System;
using System.Collections.Generic;

namespace TradinProJournal.Core.ViewModels.Trades
{
    public class TradeListItemViewModel
    {
        public int Id { get; set; }
        public string Symbol { get; set; } = string.Empty;
        public string Market { get; set; } = string.Empty;
        public string Direction { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal EntryPrice { get; set; }
        public decimal? ExitPrice { get; set; }
        public decimal PositionSize { get; set; }
        public decimal NetProfitLoss { get; set; }
        public DateTime EntryDate { get; set; }
        public DateTime? ExitDate { get; set; }
        public string? StrategyName { get; set; }
        
        // Elite Enterprise Columns
        public int SetupQuality { get; set; } = 3;
        public string? PsychologyStatus { get; set; }
        public decimal? RiskRewardRatio { get; set; }
    }

    public class TradeListViewModel
    {
        public IEnumerable<TradeListItemViewModel> Trades { get; set; } = new List<TradeListItemViewModel>();
        
        // Search & Filter Criteria
        public string? SearchSymbol { get; set; }
        public string? SelectedMarket { get; set; }
        public string? SelectedDirection { get; set; }
        public string? SelectedStatus { get; set; }
        public int? SelectedStrategyId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // Sorting
        public string? SortColumn { get; set; }
        public string SortDirection { get; set; } = "desc";

        // Quick KPI Summary Metrics for Table Header Cards
        public int WinningTrades { get; set; }
        public int LosingTrades { get; set; }
        public decimal TotalPnL { get; set; }
        public decimal WinRate { get; set; }

        // Pagination
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 15;
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }

        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;

        // Helper method for column sorting toggles in Razor Views
        public string ToggleSortDirection(string columnName)
        {
            if (SortColumn?.Equals(columnName, StringComparison.OrdinalIgnoreCase) == true)
            {
                return SortDirection.Equals("asc", StringComparison.OrdinalIgnoreCase) ? "desc" : "asc";
            }
            return "asc";
        }
    }
}