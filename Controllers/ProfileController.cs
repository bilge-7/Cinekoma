using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Cinekoma.Models;
using Cinekoma.Data;

namespace Cinekoma.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly AppDbContext _context;

        public ProfileController(
            UserManager<AppUser> userManager,
            AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

     
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var watched = await _context.WatchlistItems
                .Include(w => w.MediaItem)
                .Where(w => w.UserId == user.Id &&
                            w.Status == WatchStatus.Completed)
                .OrderByDescending(w => w.AddedAt)
                .ToListAsync();

            ViewBag.Watchlist = watched;

            return View(user);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToWatchlist(int mediaItemId)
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
                    Status = WatchStatus.Completed,
                    AddedAt = DateTime.UtcNow
                };

                _context.WatchlistItems.Add(item);
            }
            else
            {
                existingItem.Status = WatchStatus.Completed;
            }

            await _context.SaveChangesAsync();

            
            return RedirectToAction("Index", "Media");
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveFromWatchlist(int id)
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
                    w.Status == WatchStatus.Completed);

            if (item != null)
            {
                _context.WatchlistItems.Remove(item);

                await _context.SaveChangesAsync();
            }

            
            return RedirectToAction(nameof(Index));
        }
    }
}
