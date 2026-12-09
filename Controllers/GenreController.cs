using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Cinekoma.Data;
using Cinekoma.Models;

namespace Cinekoma.Controllers
{
    public class GenreController : Controller
    {
        private readonly AppDbContext _context;

        public GenreController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var genres = await _context.Genres
                .Include(g => g.MediaItems)
                .OrderBy(g => g.Name)
                .ToListAsync();

            return View(genres);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var genre = await _context.Genres
                .Include(g => g.MediaItems)
                    .ThenInclude(m => m.Creator)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (genre == null)
                return NotFound();

            return View(genre);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Name,Description")] Genre genre)
        {
            // Prevent duplicate genre names (case-insensitive)
            bool exists = await _context.Genres
                .AnyAsync(g => g.Name.ToLower() == genre.Name.Trim().ToLower());

            if (exists)
            {
                ModelState.AddModelError("Name", "This genre already exists.");
            }

            if (ModelState.IsValid)
            {
                genre.Name = genre.Name.Trim();
                genre.Description = genre.Description?.Trim();

                _context.Genres.Add(genre);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Genre '{genre.Name}' has been created successfully.";
                return RedirectToAction(nameof(Index));
            }

            return View(genre);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var genre = await _context.Genres.FindAsync(id);
            if (genre == null)
                return NotFound();

            return View(genre);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description")] Genre genre)
        {
            if (id != genre.Id)
                return NotFound();

            bool exists = await _context.Genres
                .AnyAsync(g => g.Id != id && g.Name.ToLower() == genre.Name.Trim().ToLower());

            if (exists)
            {
                ModelState.AddModelError("Name", "Another genre with this name already exists.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    genre.Name = genre.Name.Trim();
                    genre.Description = genre.Description?.Trim();

                    _context.Update(genre);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = $"Genre '{genre.Name}' has been updated.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Genres.AnyAsync(e => e.Id == genre.Id))
                        return NotFound();
                    throw;
                }
            }

            return View(genre);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var genre = await _context.Genres
                .Include(g => g.MediaItems)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (genre == null)
                return NotFound();

            return View(genre);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var genre = await _context.Genres
                .Include(g => g.MediaItems)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (genre == null)
                return NotFound();

            if (genre.MediaItems.Any())
            {
                TempData["ErrorMessage"] = $"Cannot delete '{genre.Name}' because {genre.MediaItems.Count} media item(s) are still linked to it.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.Genres.Remove(genre);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Genre '{genre.Name}' has been deleted.";
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] = "This genre cannot be deleted because it is currently in use.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
