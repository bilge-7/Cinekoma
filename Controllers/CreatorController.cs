using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Cinekoma.Data;
using Cinekoma.Models;

namespace Cinekoma.Controllers
{
    public class CreatorController : Controller
    {
        private readonly AppDbContext _context;

        public CreatorController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Creator
        public async Task<IActionResult> Index(string? searchString)
        {
            var query = _context.Creators
                .Include(c => c.MediaItems)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                var lower = searchString.Trim().ToLower();
                query = query.Where(c =>
                    c.Name.ToLower().Contains(lower) ||
                    (c.Country != null && c.Country.ToLower().Contains(lower)));
            }

            ViewData["CurrentFilter"] = searchString;
            var creators = await query.OrderBy(c => c.Name).ToListAsync();
            return View(creators);
        }

        // GET: /Creator/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var creator = await _context.Creators
                .Include(c => c.MediaItems)
                    .ThenInclude(m => m.Genre)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (creator == null) return NotFound();

            return View(creator);
        }

        // GET: /Creator/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Creator/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Country,Bio")] Creator creator)
        {
            if (ModelState.IsValid)
            {
                _context.Add(creator);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(creator);
        }

        // GET: /Creator/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var creator = await _context.Creators.FindAsync(id);
            if (creator == null) return NotFound();

            return View(creator);
        }

        // POST: /Creator/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Country,Bio")] Creator creator)
        {
            if (id != creator.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(creator);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Creators.Any(e => e.Id == creator.Id))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(creator);
        }

        // GET: /Creator/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var creator = await _context.Creators
                .Include(c => c.MediaItems)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (creator == null) return NotFound();

            return View(creator);
        }

        // POST: /Creator/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var creator = await _context.Creators.FindAsync(id);
            if (creator != null)
            {
                _context.Creators.Remove(creator);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}