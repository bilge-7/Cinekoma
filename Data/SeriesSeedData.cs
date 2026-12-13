
using Cinekoma.Models;
using Microsoft.EntityFrameworkCore;

namespace Cinekoma.Data
{
    public static class SeriesSeedData
    {
        public static async Task InitializeAsync(AppDbContext context)
        {
           
            string[] genreNames =
            {
                "Drama",
                "Comedy",
                "Action",
                "Sci-Fi",
                "Fantasy"
            };

            var genres = await context.Genres.ToListAsync();

            foreach (var name in genreNames)
            {
                if (!genres.Any(g =>
                    g.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                    var genre = new Genre
                    {
                        Name = name
                    };

                    context.Genres.Add(genre);
                    genres.Add(genre);
                }
            }

            await context.SaveChangesAsync();

           

            var series = new (string Title, int Year,
                string Genre, string Creator, string Description, string PosterUrl)[]
            {
                (
                    "Breaking Bad", 2008, "Drama",
                    "Vince Gilligan",
                    "A chemistry teacher begins producing drugs to support his family.",
                    "/images/posters/breakingbad.jpg"
                ),
                (
                    "Better Call Saul", 2015, "Drama",
                    "Vince Gilligan and Peter Gould",
                    "A struggling lawyer transforms into the criminal attorney Saul Goodman.",
                    "/images/posters/bettercallsaul.png"
                ),
                (
                    "Stranger Things", 2016, "Sci-Fi",
                    "The Duffer Brothers",
                    "A group of children discovers supernatural mysteries in their town.",
                    "/images/posters/strangerthings.webp"
                ),
                (
                    "Game of Thrones", 2011, "Fantasy",
                    "David Benioff and D. B. Weiss",
                    "Noble families compete for control of the Iron Throne.",
                    "/images/posters/got.jpg"
                ),
                (
                    "House of the Dragon", 2022, "Fantasy",
                    "Ryan Condal and George R. R. Martin",
                    "The Targaryen family faces a conflict over the throne.",
                    "/images/posters/houseofthedragon.avif"
                ),
                (
                    "Dark", 2017, "Sci-Fi",
                    "Baran bo Odar and Jantje Friese",
                    "A missing child reveals a mysterious connection between time and families.",
                    "/images/posters/dark.webp"
                ),
                (
                    "Black Mirror", 2011, "Sci-Fi",
                    "Charlie Brooker",
                    "An anthology exploring the dark consequences of technology.",
                    "/images/posters/blackmirror.webp"
                ),
                (
                    "The Last of Us", 2023, "Sci-Fi",
                    "Craig Mazin and Neil Druckmann",
                    "Two survivors travel across a world devastated by a fungal pandemic.",
                    "/images/posters/thelastofus.jpg"
                ),
                (
                    "The Walking Dead", 2010, "Action",
                    "Frank Darabont",
                    "A group of survivors struggles to survive a zombie apocalypse.",
                    "/images/posters/walkingdead.jpg"
                ),
                (
                    "The Boys", 2019, "Action",
                    "Eric Kripke",
                    "A group of vigilantes fights against corrupt superheroes.",
                    "/images/posters/theboys.jpg"
                ),
                (
                    "Sherlock", 2010, "Crime",
                    "Steven Moffat and Mark Gatiss",
                    "A modern detective solves mysterious crimes in London.",
                    "/images/posters/sherlock.jpg"
                ),
                (
                    "Peaky Blinders", 2013, "Drama",
                    "Steven Knight",
                    "A criminal family rises to power in postwar Birmingham.",
                    "/images/posters/peakyblinders.webp"
                ),
                (
                    "Narcos", 2015, "Drama",
                    "Chris Brancato, Carlo Bernard and Doug Miro",
                    "The story of powerful drug cartels and law enforcement.",
                    "/images/posters/narcos.jpg"
                ),
                (
                    "Money Heist", 2017, "Drama",
                    "Alex Pina",
                    "A criminal mastermind plans an ambitious series of robberies.",
                    "/images/posters/moneyheist.jpg"
                ),
                (
                    "Lupin", 2021, "Drama",
                    "George Kay",
                    "A clever thief seeks revenge using disguises and elaborate plans.",
                    "/images/posters/lupin.webp"
                ),
                (
                    "Wednesday", 2022, "Fantasy",
                    "Alfred Gough and Miles Millar",
                    "Wednesday Addams investigates mysteries at Nevermore Academy.",
                    "/images/posters/wednesday.jpg"
                ),
                (
                    "The Witcher", 2019, "Fantasy",
                    "Lauren Schmidt Hissrich",
                    "A monster hunter travels through a world full of magic and danger.",
                    "/images/posters/thewitcher.avif"
                ),
                (
                    "The Mandalorian", 2019, "Sci-Fi",
                    "Jon Favreau",
                    "A bounty hunter protects a mysterious child across the galaxy.",
                    "/images/posters/themandalorian.jpg"    
                ),
                (
                    "The Office", 2005, "Comedy",
                    "Greg Daniels",
                    "Employees of a paper company experience humorous office situations.",
                    "/images/posters/theoffice.jpg"
                ),
                (
                    "Friends", 1994, "Comedy",
                    "David Crane and Marta Kauffman",
                    "Six friends experience love, friendship and everyday life in New York.",
                    "/images/posters/friends.jpg"
                ),
                (
                    "How I Met Your Mother", 2005, "Comedy",
                    "Carter Bays and Craig Thomas",
                    "A man tells his children the story of how he met their mother.",
                    "/images/posters/himym.jpg"
                ),
                (
                    "Brooklyn Nine-Nine", 2013, "Comedy",
                    "Dan Goor and Michael Schur",
                    "A group of detectives solves crimes while dealing with funny situations.",
                    "/images/posters/b99.webp"
                ),
                (
                    "Modern Family", 2009, "Comedy",
                    "Christopher Lloyd and Steven Levitan",
                    "Three connected families experience the challenges of modern life.",
                    "/images/posters/modern.webp"
                ),
                (
                    "The Bear", 2022, "Comedy",
                    "Christopher Storer",
                    "A talented chef returns home to manage his family restaurant.",
                    "/images/posters/thebear.jpg"   
                ),
                (
                    "Succession", 2018, "Drama",
                    "Jesse Armstrong",
                    "A wealthy family struggles for control of a media company.",
                    "/images/posters/succession.webp"
                ),
                (
                    "The Crown", 2016, "Drama",
                    "Peter Morgan",
                    "A historical drama about the reign of Queen Elizabeth II.",
                    "/images/posters/thecrown.jpg"
                ),
                (
                    "The Queen's Gambit", 2020, "Drama",
                    "Scott Frank and Allan Scott",
                    "A young chess prodigy struggles with success and personal problems.",
                    "/images/posters/gambit.jpg"
                ),
                (
                    "Bridgerton", 2020, "Drama",
                    "Chris Van Dusen",
                    "Wealthy families experience romance and social rivalry in London.",
                    "/images/posters/bridgerton.jpg"
                ),
                (
                    "The Vampire Diaries", 2009, "Fantasy",
                    "Kevin Williamson and Julie Plec",
                    "A teenager becomes involved in a supernatural world of vampires.",
                    "/images/posters/vampire.jpg"
                ),
                (
                    "Severance", 2022, "Sci-Fi",
                    "Dan Erickson",
                    "Office workers undergo a procedure separating work and personal memories.",
                    "/images/posters/severance.webp" 
                )
            };

            
            var creators = await context.Creators.ToListAsync();

           
            var existingSeries = await context.MediaItems
            .Where(m => m.MediaType == MediaType.Series)
            .ToListAsync();

           
            foreach (var item in series)
{
           var existing = existingSeries.FirstOrDefault(m =>
            m.Title.Equals(item.Title, StringComparison.OrdinalIgnoreCase));

            if (existing != null)
            {
                if (string.IsNullOrWhiteSpace(existing.PosterUrl))
                {
                  existing.PosterUrl = item.PosterUrl;
               }

            continue; 
            }
                
                var genre = genres.First(g =>
                    g.Name.Equals(item.Genre, StringComparison.OrdinalIgnoreCase));

                
                var creator = creators.FirstOrDefault(c =>
                    c.Name.Equals(item.Creator, StringComparison.OrdinalIgnoreCase));

                if (creator == null)
                {
                    creator = new Creator
                    {
                        Name = item.Creator
                    };

                    context.Creators.Add(creator);
                    creators.Add(creator);
                }

                
                var mediaItem = new MediaItem
                {
                    Title = item.Title,
                    Description = item.Description,
                    ReleaseYear = item.Year,
                    MediaType = MediaType.Series,
                    Genre = genre,
                    Creator = creator,
                    PosterUrl = item.PosterUrl
                };

                context.MediaItems.Add(mediaItem);
            }

            
            await context.SaveChangesAsync();
        }
    }
}

        