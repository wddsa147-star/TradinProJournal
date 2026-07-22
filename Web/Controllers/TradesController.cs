using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TradinProJournal.Core.Entities;
using TradinProJournal.Core.Interfaces.Services;

namespace TradinProJournal.Web.Controllers
{
    [Authorize]
    public class TradesController : Controller
    {
        private readonly ITradeService _tradeService;
        private readonly IStrategyService _strategyService;
        private readonly ITagService _tagService;
        private readonly UserManager<ApplicationUser> _userManager;

        public TradesController(
            ITradeService tradeService,
            IStrategyService strategyService,
            ITagService tagService,
            UserManager<ApplicationUser> userManager)
        {
            _tradeService = tradeService ?? throw new ArgumentNullException(nameof(tradeService));
            _strategyService = strategyService ?? throw new ArgumentNullException(nameof(strategyService));
            _tagService = tagService ?? throw new ArgumentNullException(nameof(tagService));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var trades = await _tradeService.GetAllTradesAsync(userId, cancellationToken);
            return View(trades);
        }

        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var trade = await _tradeService.GetTradeByIdAsync(id, userId, cancellationToken);
            if (trade == null) return NotFound();

            return View(trade);
        }

        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            await PopulateStrategiesAndTagsViewBagsAsync(userId, cancellationToken);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Trade trade, int[]? selectedTagIds, CancellationToken cancellationToken)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            trade.UserId = userId;

            if (ModelState.IsValid)
            {
                await _tradeService.CreateTradeAsync(trade, selectedTagIds, cancellationToken);
                TempData["SuccessMessage"] = "Trade successfully created.";
                return RedirectToAction(nameof(Index));
            }

            await PopulateStrategiesAndTagsViewBagsAsync(userId, trade.StrategyId, selectedTagIds, cancellationToken);
            return View(trade);
        }

        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var trade = await _tradeService.GetTradeByIdAsync(id, userId, cancellationToken);
            if (trade == null) return NotFound();

            var selectedTagIds = trade.TradeTags?.Select(tt => tt.TagId).ToArray();
            await PopulateStrategiesAndTagsViewBagsAsync(userId, trade.StrategyId, selectedTagIds, cancellationToken);
            return View(trade);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Trade trade, int[]? selectedTagIds, CancellationToken cancellationToken)
        {
            if (id != trade.Id) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            trade.UserId = userId;

            if (ModelState.IsValid)
            {
                try
                {
                    await _tradeService.UpdateTradeAsync(trade, selectedTagIds, cancellationToken);
                    TempData["SuccessMessage"] = "Trade successfully updated.";
                }
                catch (Exception)
                {
                    var existing = await _tradeService.GetTradeByIdAsync(trade.Id, userId, cancellationToken);
                    if (existing == null) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            await PopulateStrategiesAndTagsViewBagsAsync(userId, trade.StrategyId, selectedTagIds, cancellationToken);
            return View(trade);
        }

        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var trade = await _tradeService.GetTradeByIdAsync(id, userId, cancellationToken);
            if (trade == null) return NotFound();

            return View(trade);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            await _tradeService.DeleteTradeAsync(id, userId, cancellationToken);
            TempData["SuccessMessage"] = "Trade successfully deleted.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateStrategiesAndTagsViewBagsAsync(string userId, object? selectedStrategy = null, int[]? selectedTags = null, CancellationToken cancellationToken = default)
        {
            var strategies = await _strategyService.GetAllStrategiesAsync(userId, cancellationToken);
            ViewBag.StrategyId = new SelectList(strategies, "Id", "Name", selectedStrategy);

            var tags = await _tagService.GetAllTagsAsync(userId, cancellationToken);
            ViewBag.AllTags = tags;
            ViewBag.SelectedTagIds = selectedTags ?? Array.Empty<int>();
        }
    }
}