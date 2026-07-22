using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TradinProJournal.Core.ViewModels.Trades
{
    public class TradeListViewModel
    {
        public IEnumerable<TradeListItemViewModel> Trades { get; set; } = new List<TradeListItemViewModel>();

        // Filters
        public string? SearchSymbol { get; set; }
        public string? SelectedMarket { get; set; }
        public string? SelectedDirection { get; set; }
        public string? SelectedStatus { get; set; }
        public int? SelectedStrategyId { get; set; }

        // Date Filtering
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // Sorting
        public string? SortColumn { get; set; }
        public string SortDirection { get; set; } = "desc";

        // Table KPI Summary
        public int WinningTrades { get; set; }
        public int LosingTrades { get; set; }
        public decimal TotalPnL { get; set; }
        public decimal WinRate { get; set; }

        // Pagination
        public int PageNumber { get; set; } = 1;

        [Range(5, 100, ErrorMessage = "Page size must be between 5 and 100.")]
        public int PageSize { get; set; } = 15;

        public int TotalPages { get; set; }
        public int TotalCount { get; set; }

        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
        public bool HasData => TotalCount > 0;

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