using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TradinProJournal.Core.Entities;
using TradinProJournal.Core.Interfaces.Services;

namespace TradinProJournal.Web.Controllers
{
    [Authorize]
    public class StrategiesController : Controller
    {
        private readonly IStrategyService _strategyService;
        private readonly ITradeService _tradeService;
        private readonly UserManager<ApplicationUser> _userManager;

        public StrategiesController(
            IStrategyService strategyService, 
            ITradeService tradeService, 
            UserManager<ApplicationUser> userManager)
        {
            _strategyService = strategyService ?? throw new ArgumentNullException(nameof(strategyService));
            _tradeService = tradeService ?? throw new ArgumentNullException(nameof(tradeService));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var strategies = await _strategyService.GetAllStrategiesAsync(userId, cancellationToken);
            return View(strategies);
        }

        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var strategy = await _strategyService.GetStrategyByIdAsync(id, userId, cancellationToken);
            if (strategy == null) return NotFound();

            return View(strategy);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Strategy strategy, CancellationToken cancellationToken)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            strategy.UserId = userId;

            // Duplicate strategy name validation
            var existingStrategies = await _strategyService.GetAllStrategiesAsync(userId, cancellationToken);
            if (existingStrategies.Any(s => string.Equals(s.Name?.Trim(), strategy.Name?.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError(nameof(strategy.Name), "A strategy with this name already exists.");
            }

            if (ModelState.IsValid)
            {
                await _strategyService.CreateStrategyAsync(strategy, cancellationToken);
                TempData["SuccessMessage"] = "Strategy successfully created.";
                return RedirectToAction(nameof(Index));
            }
            return View(strategy);
        }

        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var strategy = await _strategyService.GetStrategyByIdAsync(id, userId, cancellationToken);
            if (strategy == null) return NotFound();

            return View(strategy);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Strategy strategy, CancellationToken cancellationToken)
        {
            if (id != strategy.Id) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var existingStrategy = await _strategyService.GetStrategyByIdAsync(id, userId, cancellationToken);
            if (existingStrategy == null) return NotFound();

            // Duplicate strategy name validation (excluding current strategy)
            var allStrategies = await _strategyService.GetAllStrategiesAsync(userId, cancellationToken);
            if (allStrategies.Any(s => s.Id != id && string.Equals(s.Name?.Trim(), strategy.Name?.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError(nameof(strategy.Name), "Another strategy with this name already exists.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    existingStrategy.Name = strategy.Name;
                    existingStrategy.Description = strategy.Description;

                    await _strategyService.UpdateStrategyAsync(existingStrategy, cancellationToken);
                    TempData["SuccessMessage"] = "Strategy successfully updated.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (await _strategyService.GetStrategyByIdAsync(strategy.Id, userId, cancellationToken) == null)
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(strategy);
        }

        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var strategy = await _strategyService.GetStrategyByIdAsync(id, userId, cancellationToken);
            if (strategy == null) return NotFound();

            return View(strategy);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            try
            {
                // Verify strategy usage count before deletion
                var userTrades = await _tradeService.GetAllTradesAsync(userId, cancellationToken);
                var isUsedInTrades = userTrades.Any(t => t.StrategyId == id);

                if (isUsedInTrades)
                {
                    TempData["ErrorMessage"] = "Cannot delete this strategy because it is currently assigned to one or more trades.";
                    return RedirectToAction(nameof(Index));
                }

                await _strategyService.DeleteStrategyAsync(id, userId, cancellationToken);
                TempData["SuccessMessage"] = "Strategy successfully deleted.";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while attempting to delete the strategy.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}