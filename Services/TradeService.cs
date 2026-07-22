using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.Entities;
using TradinProJournal.Core.Interfaces.Repositories;
using TradinProJournal.Core.Interfaces.Services;
using TradinProJournal.Core.ViewModels.Common;
using TradinProJournal.Core.ViewModels.Trades;

namespace TradinProJournal.Infrastructure.Services
{
    public class TradeService : ITradeService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TradeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<TradeSummaryViewModel>> GetAllTradesAsync(string userId, CancellationToken cancellationToken = default)
        {
            var trades = await _unitOfWork.Trades.GetAllByUserIdAsync(userId, cancellationToken);

            return trades.Select(t => new TradeSummaryViewModel
            {
                Id = t.Id,
                Symbol = t.Symbol,
                Side = t.Side,
                EntryDate = t.EntryDate,
                ExitDate = t.ExitDate,
                Quantity = t.Quantity,
                NetPnL = t.NetPnL,
                StrategyName = t.Strategy?.Name,
                Status = t.Status
            });
        }

        public async Task<PagedResultViewModel<TradeSummaryViewModel>> GetPagedTradesAsync(
            string userId,
            TradeFilterViewModel filter,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            var trades = await _unitOfWork.Trades.GetAllByUserIdAsync(userId, cancellationToken);
            var query = trades.AsQueryable();

            // Apply filters if provided
            if (!string.IsNullOrEmpty(filter.Symbol))
            {
                query = query.Where(t => t.Symbol.Contains(filter.Symbol, StringComparison.OrdinalIgnoreCase));
            }

            if (filter.Side.HasValue)
            {
                query = query.Where(t => t.Side == filter.Side.Value);
            }

            if (filter.StartDate.HasValue)
            {
                query = query.Where(t => t.EntryDate >= filter.StartDate.Value);
            }

            if (filter.EndDate.HasValue)
            {
                query = query.Where(t => t.EntryDate <= filter.EndDate.Value);
            }

            if (filter.StrategyId.HasValue)
            {
                query = query.Where(t => t.StrategyId == filter.StrategyId.Value);
            }

            var totalItems = query.Count();
            var items = query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new TradeSummaryViewModel
                {
                    Id = t.Id,
                    Symbol = t.Symbol,
                    Side = t.Side,
                    EntryDate = t.EntryDate,
                    ExitDate = t.ExitDate,
                    Quantity = t.Quantity,
                    NetPnL = t.NetPnL,
                    StrategyName = t.Strategy?.Name,
                    Status = t.Status
                })
                .ToList();

            return new PagedResultViewModel<TradeSummaryViewModel>
            {
                Items = items,
                TotalItems = totalItems,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<TradeDetailViewModel?> GetTradeDetailsAsync(int id, string userId, CancellationToken cancellationToken = default)
        {
            var trade = await _unitOfWork.Trades.GetByIdAndUserIdAsync(id, userId, cancellationToken);
            if (trade == null) return null;

            return new TradeDetailViewModel
            {
                Id = trade.Id,
                Symbol = trade.Symbol,
                Side = trade.Side,
                EntryDate = trade.EntryDate,
                ExitDate = trade.ExitDate,
                Quantity = trade.Quantity,
                EntryPrice = trade.EntryPrice,
                ExitPrice = trade.ExitPrice,
                Commission = trade.Commission,
                NetPnL = trade.NetPnL,
                StrategyName = trade.Strategy?.Name,
                Notes = trade.Notes,
                Status = trade.Status,
                Tags = trade.TradeTags?.Select(tt => tt.Tag.Name).ToList() ?? new List<string>()
            };
        }

        public async Task<TradeCreateEditViewModel?> GetTradeForEditAsync(int id, string userId, CancellationToken cancellationToken = default)
        {
            var trade = await _unitOfWork.Trades.GetByIdAndUserIdAsync(id, userId, cancellationToken);
            if (trade == null) return null;

            return new TradeCreateEditViewModel
            {
                Id = trade.Id,
                Symbol = trade.Symbol,
                Side = trade.Side,
                EntryDate = trade.EntryDate,
                ExitDate = trade.ExitDate,
                Quantity = trade.Quantity,
                EntryPrice = trade.EntryPrice,
                ExitPrice = trade.ExitPrice,
                Commission = trade.Commission,
                StrategyId = trade.StrategyId,
                Notes = trade.Notes,
                Status = trade.Status,
                TagIds = trade.TradeTags?.Select(tt => tt.TagId).ToList() ?? new List<int>()
            };
        }

        public async Task<int> CreateTradeAsync(TradeCreateEditViewModel model, string userId, CancellationToken cancellationToken = default)
        {
            var trade = new Trade
            {
                UserId = userId,
                Symbol = model.Symbol.ToUpperInvariant(),
                Side = model.Side,
                EntryDate = model.EntryDate,
                ExitDate = model.ExitDate,
                Quantity = model.Quantity,
                EntryPrice = model.EntryPrice,
                ExitPrice = model.ExitPrice,
                Commission = model.Commission,
                StrategyId = model.StrategyId,
                Notes = model.Notes,
                Status = model.Status
            };

            // Calculate Net PnL (basic calculation based on side)
            decimal grossPnL = model.Side == TradeSide.Long
                ? (model.ExitPrice - model.EntryPrice) * model.Quantity
                : (model.EntryPrice - model.ExitPrice) * model.Quantity;
            trade.NetPnL = grossPnL - model.Commission;

            await _unitOfWork.Trades.AddAsync(trade, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return trade.Id;
        }

        public async Task UpdateTradeAsync(TradeCreateEditViewModel model, string userId, CancellationToken cancellationToken = default)
        {
            var trade = await _unitOfWork.Trades.GetByIdAndUserIdAsync(model.Id, userId, cancellationToken);
            if (trade == null) return;

            trade.Symbol = model.Symbol.ToUpperInvariant();
            trade.Side = model.Side;
            trade.EntryDate = model.EntryDate;
            trade.ExitDate = model.ExitDate;
            trade.Quantity = model.Quantity;
            trade.EntryPrice = model.EntryPrice;
            trade.ExitPrice = model.ExitPrice;
            trade.Commission = model.Commission;
            trade.StrategyId = model.StrategyId;
            trade.Notes = model.Notes;
            trade.Status = model.Status;

            decimal grossPnL = model.Side == TradeSide.Long
                ? (model.ExitPrice - model.EntryPrice) * model.Quantity
                : (model.EntryPrice - model.ExitPrice) * model.Quantity;
            trade.NetPnL = grossPnL - model.Commission;

            _unitOfWork.Trades.Update(trade);
            await _unitOfWork.CompleteAsync(cancellationToken);
        }

        public async Task DeleteTradeAsync(int id, string userId, CancellationToken cancellationToken = default)
        {
            var trade = await _unitOfWork.Trades.GetByIdAndUserIdAsync(id, userId, cancellationToken);
            if (trade != null)
            {
                _unitOfWork.Trades.Remove(trade);
                await _unitOfWork.CompleteAsync(cancellationToken);
            }
        }
    }
}