using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Cinekoma.Data;
using Cinekoma.Models;

namespace Cinekoma.Controllers
{
    public class ReviewController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public ReviewController(AppDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Review
        public async Task<IActionResult> Index(int? mediaItemId)
        {
            var query = _context.Reviews
                .AsNoTracking()
                .Include(r => r.MediaItem)
                .Include(r => r.User)
                .AsQueryable();

            if (mediaItemId.HasValue)
            {
                query = query.Where(r => r.MediaItemId == mediaItemId.Value);
                var media = await _context.MediaItems.FindAsync(mediaItemId.Value);
                ViewData["FilteredMediaTitle"] = media?.Title;
            }

            var reviews = await query
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(reviews);
        }

        // GET: /Review/MyReviews
        [Authorize]
        public async Task<IActionResult> MyReviews()
        {
            var currentUserId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(currentUserId))
                return Challenge();

            var myReviews = await _context.Reviews
                .AsNoTracking()
                .Include(r => r.MediaItem)
                .Where(r => r.UserId == currentUserId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(myReviews);
        }

        // GET: /Review/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var review = await _context.Reviews
                .AsNoTracking()
                .Include(r => r.MediaItem)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (review == null)
                return NotFound();

            return View(review);
        }

        // GET: /Review/Create?mediaItemId=5
        [Authorize]
        public async Task<IActionResult> Create(int? mediaItemId, bool returnToMedia = false)
        {
            await PopulateMediaItemsDropDownList(mediaItemId);
            ViewBag.ReturnToMedia = returnToMedia;

            var review = new Review();
            if (mediaItemId.HasValue)
            {
                review.MediaItemId = mediaItemId.Value;
            }

            return View(review);
        }

        // POST: /Review/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create([Bind("MediaItemId,Rating,Comment")] Review review, bool returnToMedia = false)
        {
            var currentUserId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(currentUserId))
                return Challenge();

            ModelState.Remove("UserId");
            review.UserId = currentUserId;
            review.CreatedAt = DateTime.UtcNow;

            bool mediaExists = await _context.MediaItems.AnyAsync(m => m.Id == review.MediaItemId);
            if (!mediaExists)
            {
                ModelState.AddModelError("MediaItemId", "Please select a valid movie, series, or anime.");
            }

            bool alreadyReviewed = await _context.Reviews
                .AnyAsync(r => r.MediaItemId == review.MediaItemId && r.UserId == currentUserId);

            if (alreadyReviewed)
            {
                ModelState.AddModelError(string.Empty, "You have already submitted a review for this title.");
            }

            if (ModelState.IsValid)
            {
                review.Comment = review.Comment.Trim();

                _context.Reviews.Add(review);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Your review has been posted.";

                if (returnToMedia)
                    return RedirectToAction("Details", "Media", new { id = review.MediaItemId });

                return RedirectToAction(nameof(Index));
            }

            await PopulateMediaItemsDropDownList(review.MediaItemId);
            ViewBag.ReturnToMedia = returnToMedia;
            return View(review);
        }

        // GET: /Review/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int? id, bool returnToMedia = false)
        {
            if (id == null)
                return NotFound();

            var review = await _context.Reviews
                .Include(r => r.MediaItem)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (review == null)
                return NotFound();

            if (!CanModifyReview(review))
                return Forbid();

            ViewBag.ReturnToMedia = returnToMedia;
            return View(review);
        }

        // POST: /Review/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Edit(int id, [Bind("Id,MediaItemId,Rating,Comment")] Review formReview, bool returnToMedia = false)
        {
            if (id != formReview.Id)
                return NotFound();

            var existingReview = await _context.Reviews
                .Include(r => r.MediaItem)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (existingReview == null)
                return NotFound();

            if (!CanModifyReview(existingReview))
                return Forbid();

            ModelState.Remove("UserId");

            if (ModelState.IsValid)
            {
                try
                {
                    existingReview.Rating = formReview.Rating;
                    existingReview.Comment = formReview.Comment.Trim();

                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Your review has been updated.";

                    if (returnToMedia)
                        return RedirectToAction("Details", "Media", new { id = existingReview.MediaItemId });

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Reviews.AnyAsync(e => e.Id == id))
                        return NotFound();
                    throw;
                }
            }

            formReview.MediaItem = existingReview.MediaItem;
            ViewBag.ReturnToMedia = returnToMedia;
            return View(formReview);
        }

        // GET: /Review/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(int? id, bool returnToMedia = false)
        {
            if (id == null)
                return NotFound();

            var review = await _context.Reviews
                .AsNoTracking()
                .Include(r => r.MediaItem)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (review == null)
                return NotFound();

            if (!CanModifyReview(review))
                return Forbid();

            ViewBag.ReturnToMedia = returnToMedia;
            return View(review);
        }

        // POST: /Review/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id, bool returnToMedia = false)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
                return NotFound();

            if (!CanModifyReview(review))
                return Forbid();

            int mediaItemId = review.MediaItemId;

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Review has been deleted.";

            if (returnToMedia)
                return RedirectToAction("Details", "Media", new { id = mediaItemId });

            return RedirectToAction(nameof(Index));
        }

        private bool CanModifyReview(Review review)
        {
            var currentUserId = _userManager.GetUserId(User);
            return review.UserId == currentUserId || User.IsInRole("Admin");
        }

        private async Task PopulateMediaItemsDropDownList(int? selectedMediaItemId = null)
        {
            var rawMediaItems = await _context.MediaItems
                .AsNoTracking()
                .Select(m => new
                {
                    m.Id,
                    m.Title,
                    ReviewCount = m.Reviews.Count
                })
                .ToListAsync();

            var uniqueMediaItems = rawMediaItems
                .GroupBy(m => m.Title.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => g
                    .OrderByDescending(m => selectedMediaItemId.HasValue && m.Id == selectedMediaItemId.Value)
                    .ThenByDescending(m => m.ReviewCount)
                    .ThenBy(m => m.Id)
                    .First())
                .OrderBy(m => m.Title)
                .Select(m => new { m.Id, m.Title })
                .ToList();

            ViewBag.MediaItems = new SelectList(uniqueMediaItems, "Id", "Title", selectedMediaItemId);
        }
    }
}
