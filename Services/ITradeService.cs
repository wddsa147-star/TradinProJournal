using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TradinProJournal.Models;

namespace TradinProJournal.Services
{
    public interface ITradeService
    {
        Task<List<Trade>> GetUserTradesAsync(string userId);

        Task<Trade?> GetTradeByIdAsync(int id, string userId);

        Task<Trade> CreateTradeAsync(Trade trade, string userId, IEnumerable<string>? tags = null, IEnumerable<ChecklistItem>? checklist = null);

        Task<Trade?> UpdateTradeAsync(Trade trade, string userId, IEnumerable<string>? tags = null, IEnumerable<ChecklistItem>? checklist = null);

        Task<bool> DeleteTradeAsync(int id, string userId);

        Task<TradeScreenshot?> AddScreenshotAsync(int tradeId, string userId, string filePath, string? caption = null);

        Task<bool> DeleteScreenshotAsync(int screenshotId, string userId);

        Task<List<Tag>> GetUserTagsAsync(string userId);

        Task<List<Trade>> GetTradesByDateRangeAsync(string userId, DateTime startDate, DateTime endDate);

        Task<List<Trade>> SearchTradesAsync(string userId, string? searchTerm, string? symbol, string? strategy, string? session, TradeStatus? status);
    }
}