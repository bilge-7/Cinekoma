using Cinekoma.Models;

namespace Cinekoma.Data
{
    public static class GenreSeeder
    {
        public static void Seed(AppDbContext context)
        {
            var defaultGenres = new List<Genre>
            {
                new Genre { Name = "Action", Description = "High-energy stories featuring physical stunts, battles, and fast-paced sequences." },
                new Genre { Name = "Adventure", Description = "Exciting journeys, exploration, and quests in unfamiliar worlds." },
                new Genre { Name = "Animation", Description = "Hand-drawn, 3D, or stop-motion animated films, series, and anime." },
                new Genre { Name = "Comedy", Description = "Lighthearted and humorous stories designed to entertain and amuse." },
                new Genre { Name = "Crime", Description = "Stories centered around criminal acts, investigations, and the justice system." },
                new Genre { Name = "Documentary", Description = "Non-fiction works exploring real-world events, people, and topics." },
                new Genre { Name = "Drama", Description = "Character-driven narratives focusing on realistic emotional themes and conflict." },
                new Genre { Name = "Fantasy", Description = "Stories set in magical or mythical universes beyond the laws of reality." },
                new Genre { Name = "Horror", Description = "Suspenseful and frightening stories crafted to evoke fear and dread." },
                new Genre { Name = "Isekai", Description = "Stories where characters are transported to, reborn, or trapped in a parallel or fantasy universe." },
                new Genre { Name = "Romance", Description = "Narratives centered on love, emotional relationships, and personal connections." },
                new Genre { Name = "Sci-Fi", Description = "Speculative stories exploring futuristic technology, space, and science." },
                new Genre { Name = "Shonen", Description = "Anime and manga aimed primarily at a young male audience, often featuring action, friendship, and personal growth." },
                new Genre { Name = "Shoujo", Description = "Anime and manga aimed primarily at a young female audience, focusing on romance, relationships, and emotional drama." },
                new Genre { Name = "Thriller", Description = "Tense, fast-paced plots filled with mystery, twists, and high stakes." }
            };

            var existingNames = context.Genres
                .Select(g => g.Name.ToLower())
                .ToHashSet();

            var missingGenres = defaultGenres
                .Where(g => !existingNames.Contains(g.Name.ToLower()))
                .ToList();

            if (missingGenres.Any())
            {
                context.Genres.AddRange(missingGenres);
                context.SaveChanges();
            }
        }
    }
}

