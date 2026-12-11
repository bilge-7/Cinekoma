using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Cinekoma.Models;
using Cinekoma.Data;

namespace Cinekoma.Controllers
{
    [Authorize]
    public class WatchlistController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public WatchlistController(
            AppDbContext context,
            UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var watchlist = await _context.WatchlistItems
                .Include(w => w.MediaItem)
                .Where(w => w.UserId == userId &&
                            w.Status == WatchStatus.PlanToWatch)
                .OrderByDescending(w => w.AddedAt)
                .ToListAsync();

            return View(watchlist);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int mediaItemId)
        {
            var userId = _userManager.GetUserId(User);

            if (userId == null)
            {
                return Challenge();
            }

            var mediaExists = await _context.MediaItems
                .AnyAsync(m => m.Id == mediaItemId);

            if (!mediaExists)
            {
                return NotFound();
            }

            var existingItem = await _context.WatchlistItems
                .FirstOrDefaultAsync(w =>
                    w.UserId == userId &&
                    w.MediaItemId == mediaItemId);

            if (existingItem == null)
            {
                var item = new WatchlistItem
                {
                    UserId = userId,
                    MediaItemId = mediaItemId,
                    Status = WatchStatus.PlanToWatch,
                    AddedAt = DateTime.UtcNow
                };

                _context.WatchlistItems.Add(item);

                await _context.SaveChangesAsync();
            }

            
            return RedirectToAction("Index", "Media");
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int id)
        {
            var userId = _userManager.GetUserId(User);

            if (userId == null)
            {
                return Challenge();
            }

            var item = await _context.WatchlistItems
                .FirstOrDefaultAsync(w =>
                    w.Id == id &&
                    w.UserId == userId &&
                    w.Status == WatchStatus.PlanToWatch);

            if (item != null)
            {
                _context.WatchlistItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            
            return RedirectToAction(nameof(Index));
        }
    }
}
