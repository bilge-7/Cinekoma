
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
                string Genre, string Creator, string Description)[]
            {
                (
                    "Breaking Bad", 2008, "Drama",
                    "Vince Gilligan",
                    "A chemistry teacher begins producing drugs to support his family."
                ),
                (
                    "Better Call Saul", 2015, "Drama",
                    "Vince Gilligan and Peter Gould",
                    "A struggling lawyer transforms into the criminal attorney Saul Goodman."
                ),
                (
                    "Stranger Things", 2016, "Sci-Fi",
                    "The Duffer Brothers",
                    "A group of children discovers supernatural mysteries in their town."
                ),
                (
                    "Game of Thrones", 2011, "Fantasy",
                    "David Benioff and D. B. Weiss",
                    "Noble families compete for control of the Iron Throne."
                ),
                (
                    "House of the Dragon", 2022, "Fantasy",
                    "Ryan Condal and George R. R. Martin",
                    "The Targaryen family faces a conflict over the throne."
                ),
                (
                    "Dark", 2017, "Sci-Fi",
                    "Baran bo Odar and Jantje Friese",
                    "A missing child reveals a mysterious connection between time and families."
                ),
                (
                    "Black Mirror", 2011, "Sci-Fi",
                    "Charlie Brooker",
                    "An anthology exploring the dark consequences of technology."
                ),
                (
                    "The Last of Us", 2023, "Sci-Fi",
                    "Craig Mazin and Neil Druckmann",
                    "Two survivors travel across a world devastated by a fungal pandemic."
                ),
                (
                    "The Walking Dead", 2010, "Action",
                    "Frank Darabont",
                    "A group of survivors struggles to survive a zombie apocalypse."
                ),
                (
                    "The Boys", 2019, "Action",
                    "Eric Kripke",
                    "A group of vigilantes fights against corrupt superheroes."
                ),
                (
                    "Sherlock", 2010, "Drama",
                    "Steven Moffat and Mark Gatiss",
                    "A modern detective solves mysterious crimes in London."
                ),
                (
                    "Peaky Blinders", 2013, "Drama",
                    "Steven Knight",
                    "A criminal family rises to power in postwar Birmingham."
                ),
                (
                    "Narcos", 2015, "Drama",
                    "Chris Brancato, Carlo Bernard and Doug Miro",
                    "The story of powerful drug cartels and law enforcement."
                ),
                (
                    "Money Heist", 2017, "Drama",
                    "Alex Pina",
                    "A criminal mastermind plans an ambitious series of robberies."
                ),
                (
                    "Lupin", 2021, "Drama",
                    "George Kay",
                    "A clever thief seeks revenge using disguises and elaborate plans."
                ),
                (
                    "Wednesday", 2022, "Fantasy",
                    "Alfred Gough and Miles Millar",
                    "Wednesday Addams investigates mysteries at Nevermore Academy."
                ),
                (
                    "The Witcher", 2019, "Fantasy",
                    "Lauren Schmidt Hissrich",
                    "A monster hunter travels through a world full of magic and danger."
                ),
                (
                    "The Mandalorian", 2019, "Sci-Fi",
                    "Jon Favreau",
                    "A bounty hunter protects a mysterious child across the galaxy."
                ),
                (
                    "The Office", 2005, "Comedy",
                    "Greg Daniels",
                    "Employees of a paper company experience humorous office situations."
                ),
                (
                    "Friends", 1994, "Comedy",
                    "David Crane and Marta Kauffman",
                    "Six friends experience love, friendship and everyday life in New York."
                ),
                (
                    "How I Met Your Mother", 2005, "Comedy",
                    "Carter Bays and Craig Thomas",
                    "A man tells his children the story of how he met their mother."
                ),
                (
                    "Brooklyn Nine-Nine", 2013, "Comedy",
                    "Dan Goor and Michael Schur",
                    "A group of detectives solves crimes while dealing with funny situations."
                ),
                (
                    "Modern Family", 2009, "Comedy",
                    "Christopher Lloyd and Steven Levitan",
                    "Three connected families experience the challenges of modern life."
                ),
                (
                    "The Bear", 2022, "Comedy",
                    "Christopher Storer",
                    "A talented chef returns home to manage his family restaurant."
                ),
                (
                    "Succession", 2018, "Drama",
                    "Jesse Armstrong",
                    "A wealthy family struggles for control of a media company."
                ),
                (
                    "The Crown", 2016, "Drama",
                    "Peter Morgan",
                    "A historical drama about the reign of Queen Elizabeth II."
                ),
                (
                    "The Queen's Gambit", 2020, "Drama",
                    "Scott Frank and Allan Scott",
                    "A young chess prodigy struggles with success and personal problems."
                ),
                (
                    "Bridgerton", 2020, "Drama",
                    "Chris Van Dusen",
                    "Wealthy families experience romance and social rivalry in London."
                ),
                (
                    "The Vampire Diaries", 2009, "Fantasy",
                    "Kevin Williamson and Julie Plec",
                    "A teenager becomes involved in a supernatural world of vampires."
                ),
                (
                    "Severance", 2022, "Sci-Fi",
                    "Dan Erickson",
                    "Office workers undergo a procedure separating work and personal memories."
                )
            };

            
            var creators = await context.Creators.ToListAsync();

           
            var existingTitles = await context.MediaItems
                .Where(m => m.MediaType == MediaType.Series)
                .Select(m => m.Title)
                .ToListAsync();

           
            foreach (var item in series)
            {
                
                if (existingTitles.Any(t =>
                    t.Equals(item.Title, StringComparison.OrdinalIgnoreCase)))
                {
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
                    Creator = creator
                };

                context.MediaItems.Add(mediaItem);
            }

            
            await context.SaveChangesAsync();
        }
    }
}

        