using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Cinekoma.Data;
using Cinekoma.Models;

namespace Cinekoma.Controllers
{
    public class MediaController : Controller
    {
        private readonly AppDbContext _context;

        public MediaController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Media
        // Lists all media items with optional title search
        public async Task<IActionResult> Index(string? searchString)
        {
            var mediaQuery = _context.MediaItems
                .Include(m => m.Genre)
                .Include(m => m.Creator)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                mediaQuery = mediaQuery.Where(m => m.Title.Contains(searchString));
                ViewBag.CurrentSearch = searchString;
            }

            var mediaList = await mediaQuery.ToListAsync();
            return View(mediaList);
        }

        // GET: Media/Details/5
        // Shows full details of a media item along with its reviews
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mediaItem = await _context.MediaItems
                .Include(m => m.Genre)
                .Include(m => m.Creator)
                .Include(m => m.Reviews)
                    .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (mediaItem == null)
            {
                return NotFound();
            }

            return View(mediaItem);
        }

        // GET: Media/Create
        // [Authorize(Roles = "Admin")] -> Uncomment after AccountController is merged
        public IActionResult Create()
        {
            PopulateDropdowns();
            return View();
        }

        // POST: Media/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        // [Authorize(Roles = "Admin")] -> Uncomment after AccountController is merged
        public async Task<IActionResult> Create(MediaItem mediaItem)
        {
            if (ModelState.IsValid)
            {
                _context.Add(mediaItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Reload dropdowns if validation fails
            PopulateDropdowns(mediaItem.GenreId, mediaItem.CreatorId);
            return View(mediaItem);
        }

        // GET: Media/Edit/5
        // [Authorize(Roles = "Admin")] -> Uncomment after AccountController is merged
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mediaItem = await _context.MediaItems.FindAsync(id);
            if (mediaItem == null)
            {
                return NotFound();
            }

            PopulateDropdowns(mediaItem.GenreId, mediaItem.CreatorId);
            return View(mediaItem);
        }

        // POST: Media/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        // [Authorize(Roles = "Admin")] -> Uncomment after AccountController is merged
        public async Task<IActionResult> Edit(int id, MediaItem mediaItem)
        {
            if (id != mediaItem.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(mediaItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MediaItemExists(mediaItem.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            PopulateDropdowns(mediaItem.GenreId, mediaItem.CreatorId);
            return View(mediaItem);
        }

        // GET: Media/Delete/5
        // [Authorize(Roles = "Admin")] -> Uncomment after AccountController is merged
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mediaItem = await _context.MediaItems
                .Include(m => m.Genre)
                .Include(m => m.Creator)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (mediaItem == null)
            {
                return NotFound();
            }

            return View(mediaItem);
        }

        // POST: Media/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        // [Authorize(Roles = "Admin")] -> Uncomment after AccountController is merged
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mediaItem = await _context.MediaItems.FindAsync(id);
            if (mediaItem != null)
            {
                _context.MediaItems.Remove(mediaItem);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // Helper method to populate Genre and Creator dropdowns via ViewBag
        private void PopulateDropdowns(object? selectedGenre = null, object? selectedCreator = null)
        {
            ViewBag.GenreId = new SelectList(_context.Genres.OrderBy(g => g.Name), "Id", "Name", selectedGenre);
            ViewBag.CreatorId = new SelectList(_context.Creators.OrderBy(c => c.Name), "Id", "Name", selectedCreator);
        }

        private bool MediaItemExists(int id)
        {
            return _context.MediaItems.Any(e => e.Id == id);
        }
    }
}