using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Cinekoma.Data;
using Cinekoma.Models;

namespace Cinekoma.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var allMedia = await _context.MediaItems
                .AsNoTracking()
                .Include(m => m.Genre)
                .Include(m => m.Creator)
                .Include(m => m.Reviews)
                .ToListAsync();

            var uniqueMedia = allMedia
                .GroupBy(m => m.Title.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => g
                    .OrderByDescending(m => !string.IsNullOrWhiteSpace(m.PosterUrl))
                    .ThenByDescending(m => m.Reviews.Count)
                    .ThenByDescending(m => m.Id)
                    .First())
                .ToList();

            var featuredMedia = uniqueMedia
                .OrderByDescending(m => m.Reviews.Count)
                .ThenByDescending(m => m.ReleaseYear)
                .Take(4)
                .ToList();

            var genres = await _context.Genres
                .AsNoTracking()
                .Include(g => g.MediaItems)
                .OrderBy(g => g.Name)
                .ToListAsync();

            var uniqueGenres = genres
                .GroupBy(g => g.Name.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => g
                    .OrderByDescending(x => x.MediaItems.Count)
                    .ThenBy(x => x.Id)
                    .First())
                .ToList();

            var recentReviews = await _context.Reviews
                .AsNoTracking()
                .Include(r => r.MediaItem)
                .Include(r => r.User)
                .OrderByDescending(r => r.CreatedAt)
                .Take(3)
                .ToListAsync();

            ViewBag.FeaturedMedia = featuredMedia;
            ViewBag.Genres = uniqueGenres;
            ViewBag.RecentReviews = recentReviews;
            ViewBag.TotalMediaCount = uniqueMedia.Count;
            ViewBag.TotalGenreCount = uniqueGenres.Count;
            ViewBag.TotalReviewCount = await _context.Reviews.CountAsync();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

