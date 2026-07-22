using System;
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
    public class TagsController : Controller
    {
        private readonly ITagService _tagService;
        private readonly UserManager<ApplicationUser> _userManager;

        public TagsController(ITagService tagService, UserManager<ApplicationUser> userManager)
        {
            _tagService = tagService ?? throw new ArgumentNullException(nameof(tagService));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var tags = await _tagService.GetAllTagsAsync(userId, cancellationToken);
            return View(tags);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Tag tag, CancellationToken cancellationToken)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            tag.UserId = userId;

            // Service-layer duplicate tag name validation
            if (await _tagService.TagExistsAsync(userId, tag.Name, null, cancellationToken))
            {
                ModelState.AddModelError(nameof(tag.Name), "A tag with this name already exists.");
            }

            if (ModelState.IsValid)
            {
                await _tagService.CreateTagAsync(tag, cancellationToken);
                TempData["SuccessMessage"] = "Tag successfully created.";
                return RedirectToAction(nameof(Index));
            }
            return View(tag);
        }

        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var tag = await _tagService.GetTagByIdAsync(id, userId, cancellationToken);
            if (tag == null) return NotFound();

            return View(tag);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Tag tag, CancellationToken cancellationToken)
        {
            if (id != tag.Id) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var existingTag = await _tagService.GetTagByIdAsync(id, userId, cancellationToken);
            if (existingTag == null) return NotFound();

            // Service-layer duplicate validation excluding current ID
            if (await _tagService.TagExistsAsync(userId, tag.Name, id, cancellationToken))
            {
                ModelState.AddModelError(nameof(tag.Name), "Another tag with this name already exists.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    existingTag.Name = tag.Name;
                    existingTag.Color = tag.Color;

                    await _tagService.UpdateTagAsync(existingTag, cancellationToken);
                    TempData["SuccessMessage"] = "Tag successfully updated.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (await _tagService.GetTagByIdAsync(tag.Id, userId, cancellationToken) == null)
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(tag);
        }

        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var tag = await _tagService.GetTagByIdAsync(id, userId, cancellationToken);
            if (tag == null) return NotFound();

            return View(tag);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            try
            {
                // Service-layer usage validation before deletion (optional check if assigned to trades)
                if (await _tagService.HasTradesUsingTagAsync(id, userId, cancellationToken))
                {
                    TempData["ErrorMessage"] = "Cannot delete this tag because it is currently assigned to one or more trades.";
                    return RedirectToAction(nameof(Index));
                }

                await _tagService.DeleteTagAsync(id, userId, cancellationToken);
                TempData["SuccessMessage"] = "Tag successfully deleted.";
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] = "A database error occurred while attempting to delete the tag.";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An unexpected error occurred.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}