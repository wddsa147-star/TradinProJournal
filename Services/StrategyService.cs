using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.Entities;
using TradinProJournal.Core.Interfaces.Repositories;
using TradinProJournal.Core.Interfaces.Services;
using TradinProJournal.Core.ViewModels.Strategies;

namespace TradinProJournal.Infrastructure.Services
{
    public class StrategyService : IStrategyService
    {
        private readonly IUnitOfWork _unitOfWork;

        public StrategyService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<StrategyViewModel>> GetAllStrategiesAsync(string userId, CancellationToken cancellationToken = default)
        {
            var strategies = await _unitOfWork.Strategies.GetAllByUserIdAsync(userId, cancellationToken);

            return strategies.Select(MapToViewModel);
        }

        public async Task<IEnumerable<StrategyViewModel>> GetActiveStrategiesAsync(string userId, CancellationToken cancellationToken = default)
        {
            var strategies = await _unitOfWork.Strategies.GetActiveStrategiesByUserIdAsync(userId, cancellationToken);

            return strategies.Select(MapToViewModel);
        }

        public async Task<StrategyDetailViewModel?> GetStrategyDetailsAsync(int id, string userId, CancellationToken cancellationToken = default)
        {
            var strategy = await _unitOfWork.Strategies.GetByIdAndUserIdAsync(id, userId, cancellationToken);
            if (strategy == null) return null;

            var trades = strategy.Trades ?? new List<Trade>();
            int totalTrades = trades.Count;
            int winningTrades = trades.Count(t => t.NetPnL > 0);
            int losingTrades = trades.Count(t => t.NetPnL < 0);
            decimal winRate = totalTrades > 0 ? (decimal)winningTrades / totalTrades * 100 : 0;
            decimal totalPnL = trades.Sum(t => t.NetPnL);

            decimal grossProfit = trades.Where(t => t.NetPnL > 0).Sum(t => t.NetPnL);
            decimal grossLoss = Math.Abs(trades.Where(t => t.NetPnL < 0).Sum(t => t.NetPnL));
            decimal profitFactor = grossLoss > 0 ? grossProfit / grossLoss : (grossProfit > 0 ? 999 : 0);

            return new StrategyDetailViewModel
            {
                Id = strategy.Id,
                Name = strategy.Name,
                Description = strategy.Description,
                IsActive = strategy.IsActive,
                TotalTrades = totalTrades,
                WinningTrades = winningTrades,
                LosingTrades = losingTrades,
                WinRate = winRate,
                TotalPnL = totalPnL,
                ProfitFactor = profitFactor,
                RecentTrades = trades.OrderByDescending(t => t.EntryDate).Take(10).Select(t => new TradinProJournal.Core.ViewModels.Trades.TradeSummaryViewModel
                {
                    Id = t.Id,
                    Symbol = t.Symbol,
                    Side = t.Side,
                    EntryDate = t.EntryDate,
                    ExitDate = t.ExitDate,
                    Quantity = t.Quantity,
                    NetPnL = t.NetPnL,
                    Status = t.Status
                }).ToList()
            };
        }

        public async Task<bool> StrategyNameExistsAsync(string userId, string name, int? excludeId = null, CancellationToken cancellationToken = default)
        {
            return await _unitOfWork.Strategies.ExistsByNameAsync(userId, name, excludeId, cancellationToken);
        }

        public async Task<StrategyCreateEditViewModel?> GetStrategyForEditAsync(int id, string userId, CancellationToken cancellationToken = default)
        {
            var strategy = await _unitOfWork.Strategies.GetByIdAndUserIdAsync(id, userId, cancellationToken);
            if (strategy == null) return null;

            return new StrategyCreateEditViewModel
            {
                Id = strategy.Id,
                Name = strategy.Name,
                Description = strategy.Description,
                IsActive = strategy.IsActive
            };
        }

        public async Task<int> CreateStrategyAsync(StrategyCreateEditViewModel model, string userId, CancellationToken cancellationToken = default)
        {
            var strategy = new Strategy
            {
                UserId = userId,
                Name = model.Name?.Trim() ?? string.Empty,
                Description = model.Description,
                IsActive = model.IsActive
            };

            await _unitOfWork.Strategies.AddAsync(strategy, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return strategy.Id;
        }

        public async Task UpdateStrategyAsync(StrategyCreateEditViewModel model, string userId, CancellationToken cancellationToken = default)
        {
            var strategy = await _unitOfWork.Strategies.GetByIdAndUserIdAsync(model.Id, userId, cancellationToken);
            if (strategy == null) return;

            strategy.Name = model.Name?.Trim() ?? string.Empty;
            strategy.Description = model.Description;
            strategy.IsActive = model.IsActive;

            _unitOfWork.Strategies.Update(strategy);
            await _unitOfWork.CompleteAsync(cancellationToken);
        }

        public async Task DeleteStrategyAsync(int id, string userId, CancellationToken cancellationToken = default)
        {
            var strategy = await _unitOfWork.Strategies.GetByIdAndUserIdAsync(id, userId, cancellationToken);
            if (strategy != null)
            {
                _unitOfWork.Strategies.Remove(strategy);
                await _unitOfWork.CompleteAsync(cancellationToken);
            }
        }

        private static StrategyViewModel MapToViewModel(Strategy s)
        {
            var trades = s.Trades ?? new List<Trade>();
            int totalTrades = trades.Count;
            int winningTrades = trades.Count(t => t.NetPnL > 0);
            int losingTrades = trades.Count(t => t.NetPnL < 0);
            decimal winRate = totalTrades > 0 ? (decimal)winningTrades / totalTrades * 100 : 0;
            decimal totalPnL = trades.Sum(t => t.NetPnL);

            decimal grossProfit = trades.Where(t => t.NetPnL > 0).Sum(t => t.NetPnL);
            decimal grossLoss = Math.Abs(trades.Where(t => t.NetPnL < 0).Sum(t => t.NetPnL));
            decimal profitFactor = grossLoss > 0 ? grossProfit / grossLoss : (grossProfit > 0 ? 999 : 0);

            return new StrategyViewModel
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                IsActive = s.IsActive,
                TotalTrades = totalTrades,
                WinningTrades = winningTrades,
                LosingTrades = losingTrades,
                WinRate = winRate,
                TotalPnL = totalPnL,
                ProfitFactor = profitFactor
            };
        }
    }
}