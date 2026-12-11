using Microsoft.AspNetCore.Identity;
using Cinekoma.Models;

namespace Cinekoma.Data
{
    public static class ReviewSeeder
    {
        public static void Seed(AppDbContext context)
        {
            var allMedia = context.MediaItems.ToList();
            if (!allMedia.Any())
                return;

            var hasher = new PasswordHasher<AppUser>();
            var sampleUsersData = new[]
            {
                new { UserName = "alex_cine", FullName = "Alex Mercer", Email = "alex@cinekoma.local" },
                new { UserName = "sara_otaku", FullName = "Sara Lin", Email = "sara@cinekoma.local" },
                new { UserName = "mert_film", FullName = "Mert Kaya", Email = "mert@cinekoma.local" }
            };

            var users = new List<AppUser>();

            foreach (var u in sampleUsersData)
            {
                var existingUser = context.Users.FirstOrDefault(x => x.UserName == u.UserName);
                if (existingUser == null)
                {
                    existingUser = new AppUser
                    {
                        UserName = u.UserName,
                        NormalizedUserName = u.UserName.ToUpperInvariant(),
                        Email = u.Email,
                        NormalizedEmail = u.Email.ToUpperInvariant(),
                        EmailConfirmed = true,
                        FullName = u.FullName,
                        SecurityStamp = Guid.NewGuid().ToString()
                    };
                    existingUser.PasswordHash = hasher.HashPassword(existingUser, "Cinekoma123!");
                    context.Users.Add(existingUser);
                }
                users.Add(existingUser);
            }

            context.SaveChanges();

            var customReviewPlans = new[]
            {
                new
                {
                    Title = "Gintama",
                    UserIndex = 1,
                    Rating = 10,
                    DaysAgo = 9,
                    Comment = "Unmatched comedy timing that effortlessly switches into heartfelt samurai action arcs when you least expect it."
                },
                new
                {
                    Title = "Attack on Titan",
                    UserIndex = 2,
                    Rating = 10,
                    DaysAgo = 8,
                    Comment = "Relentless tension, unforgettable soundtrack, and one of the best long-term plot payoffs in modern anime."
                },
                new
                {
                    Title = "Nana",
                    UserIndex = 1,
                    Rating = 9,
                    DaysAgo = 7,
                    Comment = "Raw, realistic, and emotionally devastating—the friendship and music scenes stay with you long after the credits."
                },
                new
                {
                    Title = "Fallen Angels",
                    UserIndex = 0,
                    Rating = 9,
                    DaysAgo = 6,
                    Comment = "Hypnotic neon cinematography and restless late-night energy; Wong Kar-wai captures urban loneliness like no one else."
                },
                new
                {
                    Title = "The Martian",
                    UserIndex = 2,
                    Rating = 8,
                    DaysAgo = 5,
                    Comment = "Smart problem-solving, crisp humor, and genuine optimism that makes survival science genuinely thrilling to watch."
                },
                new
                {
                    Title = "Gone Girl",
                    UserIndex = 0,
                    Rating = 9,
                    DaysAgo = 4,
                    Comment = "Razor-sharp psychological thriller with ice-cold twists, biting media satire, and hauntingly precise direction."
                },
                new
                {
                    Title = "Black Mirror",
                    UserIndex = 0,
                    Rating = 8,
                    DaysAgo = 3,
                    Comment = "Chilling near-future anthology episodes that hit uncomfortably close to how technology shapes human behavior."
                },
                new
                {
                    Title = "Stranger Things",
                    UserIndex = 1,
                    Rating = 8,
                    DaysAgo = 2,
                    Comment = "Great 80s synth atmosphere, lovable group chemistry, and genuinely creepy Upside Down suspense."
                },
                new
                {
                    Title = "Dark",
                    UserIndex = 2,
                    Rating = 10,
                    DaysAgo = 1,
                    Comment = "Every single detail, family tree connection, and timeline loop fits together like clockwork—absolute masterpiece."
                }
            };

            var now = DateTime.UtcNow;
            var desiredReviews = new List<Review>();

            foreach (var plan in customReviewPlans)
            {
                var media = FindMediaByTitle(allMedia, plan.Title);
                if (media == null)
                    continue;

                desiredReviews.Add(new Review
                {
                    MediaItemId = media.Id,
                    UserId = users[plan.UserIndex].Id,
                    Rating = plan.Rating,
                    Comment = plan.Comment,
                    CreatedAt = now.AddDays(-plan.DaysAgo)
                });
            }

            var seedUserIds = users.Select(u => u.Id).ToHashSet();
            var existingSeedReviews = context.Reviews
                .Where(r => seedUserIds.Contains(r.UserId))
                .ToList();

            bool alreadyUpToDate =
                existingSeedReviews.Count == desiredReviews.Count &&
                desiredReviews.All(d => existingSeedReviews.Any(e =>
                    e.MediaItemId == d.MediaItemId &&
                    e.UserId == d.UserId &&
                    e.Comment == d.Comment));

            if (alreadyUpToDate)
                return;

            if (existingSeedReviews.Any())
            {
                context.Reviews.RemoveRange(existingSeedReviews);
                context.SaveChanges();
            }

            context.Reviews.AddRange(desiredReviews);
            context.SaveChanges();
        }

        private static MediaItem? FindMediaByTitle(List<MediaItem> mediaList, string title)
        {
            var exactMatches = mediaList
                .Where(m => string.Equals(m.Title.Trim(), title, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (exactMatches.Any())
            {
                return exactMatches
                    .OrderByDescending(m => !string.IsNullOrWhiteSpace(m.PosterUrl))
                    .ThenBy(m => m.Id)
                    .First();
            }

            return mediaList
                .Where(m => m.Title.Contains(title, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(m => !string.IsNullOrWhiteSpace(m.PosterUrl))
                .ThenBy(m => m.Id)
                .FirstOrDefault();
        }
    }
}
