using Cinekoma.Models;

namespace Cinekoma.Data
{
    public static class MediaSeedData
    {
        public static void Initialize(AppDbContext context)
        {
            // Helper: Finds an existing Genre by name, or creates it if not yet seeded by teammate
            Genre GetOrCreateGenre(string name)
            {
                var genre = context.Genres.FirstOrDefault(g => g.Name.ToLower() == name.ToLower());
                if (genre == null)
                {
                    genre = new Genre { Name = name };
                    context.Genres.Add(genre);
                    context.SaveChanges();
                }
                return genre;
            }

            // Helper: Finds an existing Creator by name, or creates it
            Creator GetOrCreateCreator(string name)
            {
                var creator = context.Creators.FirstOrDefault(c => c.Name.ToLower() == name.ToLower());
                if (creator == null)
                {
                    creator = new Creator { Name = name };
                    context.Creators.Add(creator);
                    context.SaveChanges();
                }
                return creator;
            }

            // Helper: Adds a MediaItem if missing, or updates its PosterUrl if it already exists
void AddMediaIfMissing(string title, MediaType type, int year, string genreName, string creatorName, string description, string? posterUrl = null)
{
    var existingMedia = context.MediaItems.FirstOrDefault(m => m.Title.ToLower() == title.ToLower());
    if (existingMedia != null)
    {
        // Update poster if a new URL is provided
        if (!string.IsNullOrEmpty(posterUrl) && existingMedia.PosterUrl != posterUrl)
        {
            existingMedia.PosterUrl = posterUrl;
        }
        return;
    }

    var genre = GetOrCreateGenre(genreName);
    var creator = GetOrCreateCreator(creatorName);

    context.MediaItems.Add(new MediaItem
    {
        Title = title,
        MediaType = type,
        ReleaseYear = year,
        GenreId = genre.Id,
        CreatorId = creator.Id,
        Description = description,
        PosterUrl = posterUrl
    });
}

            // ========================
            // 30 ANIME
            // ========================
            AddMediaIfMissing("Sousou no Frieren", MediaType.Anime, 2023, "Shonen", "Madhouse", "An elven mage embarks on a quiet journey to understand humanity after her adventuring party's victory.", "/images/posters/frieren.jpg");
            AddMediaIfMissing("Fullmetal Alchemist: Brotherhood", MediaType.Anime, 2009, "Shonen", "Bones", "Two brothers search for the Philosopher's Stone to restore their bodies after a forbidden alchemy ritual fails.", "/images/posters/fma.jpg");
            AddMediaIfMissing("Attack on Titan", MediaType.Anime, 2013, "Shonen", "Wit Studio", "Humanity fights for survival behind giant walls against colossal man-eating creatures known as Titans.", "/images/posters/aot.jpg");
            AddMediaIfMissing("Gintama", MediaType.Anime, 2006, "Shonen", "Sunrise", "In an alternate Edo-period Japan conquered by aliens, an eccentric samurai takes odd jobs to pay his rent.", "/images/posters/gintama.jpg");
            AddMediaIfMissing("Chainsaw Man", MediaType.Anime, 2022, "Shonen", "MAPPA", "A destitute young man merges with his pet devil to become a chainsaw-wielding devil hunter.", "/images/posters/chainsawman.jpg");
            AddMediaIfMissing("Hunter x Hunter", MediaType.Anime, 2011, "Shonen", "Madhouse", "Young Gon Freecss sets out to become a licensed Hunter in hopes of finding his missing father.", "/images/posters/Hxh.jpg");
            AddMediaIfMissing("JoJo's Bizarre Adventure", MediaType.Anime, 2012, "Shonen", "David Production", "Generations of the Joestar family battle supernatural foes using unique powers and sheer willpower.", "/images/posters/jojo.jpg");
            AddMediaIfMissing("One Piece", MediaType.Anime, 1999, "Shonen", "Toei Animation", "Monkey D. Luffy and his pirate crew sail the Grand Line in search of the legendary treasure, One Piece.", "/images/posters/onepiece.jpg");
            AddMediaIfMissing("Bleach", MediaType.Anime, 2004, "Shonen", "Studio Pierrot", "Teenager Ichigo Kurosaki obtains the powers of a Soul Reaper and must defend humans from evil spirits.", "/images/posters/bleach.jpg");
            AddMediaIfMissing("Code Geass", MediaType.Anime, 2006, "Shonen", "Sunrise", "An exiled prince gains the power of absolute obedience and leads a rebellion against the Britannian Empire.", "/images/posters/codegeass.jpg");
            AddMediaIfMissing("Monster", MediaType.Anime, 2004, "Horror", "Madhouse", "A brilliant neurosurgeon risks everything to hunt down the sociopathic killer whose life he once saved.", "/images/posters/monster.jpg");
            AddMediaIfMissing("Berserk", MediaType.Anime, 1997, "Horror", "OLM", "A lone mercenary named Guts joins the Band of the Hawk in a brutal medieval world full of dark forces.", "/images/posters/berserk.jpg");
            AddMediaIfMissing("Hajime no Ippo", MediaType.Anime, 2000, "Shonen", "Madhouse", "A shy high school student discovers his hidden talent for boxing and strives to learn what it means to be strong.", "/images/posters/hajimenoippo.jpg");
            AddMediaIfMissing("Mob Psycho 100", MediaType.Anime, 2016, "Shonen", "Bones", "A powerful psychic middle schooler tries to live a normal life while keeping his overwhelming emotions in check.", "/images/posters/mobpsycho100.jpg");
            AddMediaIfMissing("The Disastrous Life of Saiki K.", MediaType.Anime, 2016, "Shonen", "J.C.Staff", "A high schooler born with every psychic ability imaginable just wants a quiet, ordinary life.", "/images/posters/saikik.jpg");
            AddMediaIfMissing("Haikyuu!!", MediaType.Anime, 2014, "Shonen", "Production I.G", "Determined to overcome his short stature, Shoyo Hinata joins Karasuno High's volleyball team to reach nationals.", "/images/posters/haikyuu.jpg");
            AddMediaIfMissing("My Hero Academia", MediaType.Anime, 2016, "Shonen", "Bones", "A powerless boy inherits the quirk of the world's greatest hero and enrolls in a prestigious hero academy.", "/images/posters/myheroacademia.jpg");
            AddMediaIfMissing("Jujutsu Kaisen", MediaType.Anime, 2020, "Shonen", "MAPPA", "A high school student swallows a cursed talisman and joins a secret organization of Jujutsu Sorcerers.", "/images/posters/jjk.jpg");
            AddMediaIfMissing("Demon Slayer", MediaType.Anime, 2019, "Shonen", "ufotable", "After his family is slaughtered by demons, Tanjiro becomes a demon slayer to cure his transformed sister.", "/images/posters/demonslayer.jpg");
            AddMediaIfMissing("Oshi no Ko", MediaType.Anime, 2023, "Shoujo", "Doga Kobo", "Reincarnated as the children of a famous pop idol, twins uncover the bright and dark sides of the entertainment industry.", "/images/posters/oshinoko.jpg");
            AddMediaIfMissing("Death Note", MediaType.Anime, 2006, "Horror", "Madhouse", "A genius student finds a notebook that kills anyone whose name is written in it, sparking a cat-and-mouse game with a master detective.", "/images/posters/deathnote.jpg");
            AddMediaIfMissing("Bungou Stray Dogs", MediaType.Anime, 2016, "Shonen", "Bones", "An orphan with a supernatural ability joins the Armed Detective Agency to solve mysteries too dangerous for the police.", "/images/posters/bsd.jpg");
            AddMediaIfMissing("Nana", MediaType.Anime, 2006, "Shoujo", "Madhouse", "Two young women with the same name but opposite personalities move to Tokyo and form an unbreakable bond.", "/images/posters/nana.jpg");
            AddMediaIfMissing("Steins;Gate", MediaType.Anime, 2011, "Isekai", "White Fox", "A self-proclaimed mad scientist accidentally invents a way to send text messages to the past, altering the timeline.", "/images/posters/steinsgate.jpg");
            AddMediaIfMissing("Naruto Shippuden", MediaType.Anime, 2007, "Shonen", "Studio Pierrot", "Returning after years of training, Naruto Uzumaki faces the Akatsuki while trying to bring his friend Sasuke back.", "/images/posters/naruto.jpg");
            AddMediaIfMissing("Tokyo Ghoul", MediaType.Anime, 2014, "Horror", "Studio Pierrot", "A college student survives a deadly encounter only to become a half-ghoul caught between two worlds.", "/images/posters/tokyoghoul.jpg");
            AddMediaIfMissing("Kaguya-sama: Love Is War", MediaType.Anime, 2019, "Romance", "A-1 Pictures", "Two proud student council geniuses wage psychological warfare to make the other confess their love first.", "/images/posters/kaguya.jpg");
            AddMediaIfMissing("Horimiya", MediaType.Anime, 2021, "Romance", "CloverWorks", "Two classmates who hide their true selves at school unexpectedly discover each other's secret lives and grow close.", "/images/posters/horimiya.jpg");
            AddMediaIfMissing("Another", MediaType.Anime, 2012, "Horror", "P.A. Works", "A transfer student uncovers a deadly curse haunting his new class and a mysterious girl nobody else acknowledges.", "/images/posters/another.jpg");
            AddMediaIfMissing("The Promised Neverland", MediaType.Anime, 2019, "Horror", "CloverWorks", "Gifted orphans discover the horrifying truth behind their idyllic orphanage and plot a desperate escape.", "/images/posters/thepromisedneverland.jpg");

            // ========================
            // 30 FILMS
            // ========================
            AddMediaIfMissing("Dancer in the Dark", MediaType.Film, 2000, "Drama", "Lars von Trier", "A factory worker losing her eyesight saves every penny to pay for an operation that will save her son from the same fate.", "/images/posters/dancerinthedark.jpg");
            AddMediaIfMissing("Fallen Angels", MediaType.Film, 1995, "Drama", "Wong Kar-wai", "A disillusioned hitman and his enigmatic partner drift through the neon-lit nights of Hong Kong.", "/images/posters/fallenangels.jpg");
            AddMediaIfMissing("Dead Poets Society", MediaType.Film, 1989, "Drama", "Peter Weir", "An unconventional English teacher inspires his boarding school students to seize the day through poetry.", "/images/posters/deadpoets.jpg");
            AddMediaIfMissing("Interstellar", MediaType.Film, 2014, "Sci-Fi", "Christopher Nolan", "A team of astronauts travels through a wormhole near Saturn in search of a new habitable home for humanity.", "/images/posters/interstellar.jpg");
            AddMediaIfMissing("The Martian", MediaType.Film, 2015, "Sci-Fi", "Ridley Scott", "Presumed dead and left behind on Mars, an astronaut uses his ingenuity and botany skills to survive.", "/images/posters/themartian.jpg");
            AddMediaIfMissing("Home Alone", MediaType.Film, 1990, "Adventure", "Chris Columbus", "Accidentally left behind for Christmas, an eight-year-old defends his house from two bumbling burglars.", "/images/posters/homealone.jpeg");
            AddMediaIfMissing("Chungking Express", MediaType.Film, 1994, "Drama", "Wong Kar-wai", "Two melancholic Hong Kong policemen cross paths with quirky women while navigating heartbreak and longing.", "/images/posters/chungking.webp");
            AddMediaIfMissing("Dune: Part One", MediaType.Film, 2021, "Sci-Fi", "Denis Villeneuve", "Young Paul Atreides travels to the dangerous desert planet Arrakis to secure the future of his family and people.", "/images/posters/dune1.jpg");
            AddMediaIfMissing("Dune: Part Two", MediaType.Film, 2024, "Sci-Fi", "Denis Villeneuve", "Paul Atreides unites with the Fremen of Arrakis while seeking revenge against the conspirators who destroyed his family.", "/images/posters/dune2.jpg");
            AddMediaIfMissing("Charlie and the Chocolate Factory", MediaType.Film, 2005, "Adventure", "Tim Burton", "A kind-hearted boy wins a golden ticket to tour the eccentric Willy Wonka's magical chocolate factory.", "/images/posters/charlie.jpg");
            AddMediaIfMissing("Little Fish", MediaType.Film, 2020, "Sci-Fi", "Chad Hartigan", "A couple fights to hold their relationship together as a memory-loss virus spreads across the world.", "/images/posters/littlefish.jpg");
            AddMediaIfMissing("Big Fish", MediaType.Film, 2003, "Adventure", "Tim Burton", "A son tries to separate fact from fiction in the fantastical life stories of his dying father.", "/images/posters/bigfish.jpg");
            AddMediaIfMissing("Lady Bird", MediaType.Film, 2017, "Drama", "Greta Gerwig", "A fiercely independent teenager navigates her senior year of high school and a turbulent bond with her mother.", "/images/posters/ladybird.jpg");
            AddMediaIfMissing("Gone Girl", MediaType.Film, 2014, "Drama", "David Fincher", "When his wife mysteriously disappears, a husband finds himself at the center of an intense media spotlight.", "/images/posters/gonegirl.jpg");
            AddMediaIfMissing("Spider-Man: Into the Spider-Verse", MediaType.Film, 2018, "Animation", "Bob Persichetti", "Teenager Miles Morales becomes Spider-Man and teams up with counterparts from other dimensions to stop a threat.", "/images/posters/spiderman.jpg");
            AddMediaIfMissing("Spider-Man: Across the Spider-Verse", MediaType.Film, 2023, "Animation", "Joaquim Dos Santos", "Miles Morales catapults across the Multiverse and clashes with an elite team of Spider-People.", "/images/posters/spiderman2.jpg");
            AddMediaIfMissing("The Grand Budapest Hotel", MediaType.Film, 2014, "Adventure", "Wes Anderson", "A legendary concierge and his young lobby boy become entangled in the theft of a priceless Renaissance painting.", "/images/posters/grandbudapest.jpg");
            AddMediaIfMissing("Fantastic Mr. Fox", MediaType.Film, 2009, "Animation", "Wes Anderson", "A clever fox can't resist one last raid on three mean farmers, putting his family and animal community in danger.", "/images/posters/fantasticmrfox.jpg");
            AddMediaIfMissing("My Neighbor Totoro", MediaType.Film, 1988, "Animation", "Hayao Miyazaki", "Two young sisters move to the countryside and befriend playful forest spirits, including the giant Totoro.", "/images/posters/totoro.jpg");
            AddMediaIfMissing("Spirited Away", MediaType.Film, 2001, "Animation", "Hayao Miyazaki", "A young girl wanders into a world of spirits and must work in a magical bathhouse to free her parents.", "/images/posters/spiritedaway.webp");
            AddMediaIfMissing("Kiki's Delivery Service", MediaType.Film, 1989, "Animation", "Hayao Miyazaki", "A young witch moves to a seaside town for her year of independent training and starts a flying delivery service.", "/images/posters/kiki.jpg");
            AddMediaIfMissing("Rush", MediaType.Film, 2013, "Action", "Ron Howard", "The fierce 1970s Formula 1 rivalry between disciplined Niki Lauda and charismatic James Hunt.", "/images/posters/rush.jpg");
            AddMediaIfMissing("The Thing", MediaType.Film, 1982, "Sci-Fi", "John Carpenter", "An Antarctic research team is hunted by a shape-shifting alien organism that imitates its victims.", "/images/posters/thing.jpg");
            AddMediaIfMissing("Project Hail Mary", MediaType.Film, 2026, "Sci-Fi", "Phil Lord & Christopher Miller", "A lone astronaut wakes up on a spaceship with no memory and must solve a cosmic crisis to save Earth.", "/images/posters/hailmary.jpg");
            AddMediaIfMissing("Primetime", MediaType.Film, 2025, "Drama", "Lance Oppenheim", "A gripping drama exploring the behind-the-scenes world of television journalism and moral boundaries.", "/images/posters/primetime.webp");
            AddMediaIfMissing("Hamnet", MediaType.Film, 2025, "Drama", "Chloé Zhao", "The poignant story of Agnes and William Shakespeare as they cope with the loss of their young son.", "/images/posters/hamnet.jpg");
            AddMediaIfMissing("Perfect Days", MediaType.Film, 2023, "Drama", "Wim Wenders", "A Tokyo toilet cleaner finds quiet joy in music, books, and the small everyday moments of his routine.", "/images/posters/perfectdays.jpg");
            AddMediaIfMissing("Pearl", MediaType.Film, 2022, "Drama", "Ti West", "Trapped on her family's isolated farm in 1918, a young woman's dreams of stardom spiral into madness.", "/images/posters/pearl.jpg");
            AddMediaIfMissing("Past Lives", MediaType.Film, 2023, "Drama", "Celine Song", "Two childhood sweethearts are reunited in New York decades later, confronting destiny and the choices that shaped their lives.", "/images/posters/pastlives.webp");
            AddMediaIfMissing("Marty Supreme", MediaType.Film, 2025, "Drama", "Josh Safdie", "A charismatic and relentless dream-chaser strives for greatness in the competitive world of 1950s table tennis.", "/images/posters/martysupreme.jpg");

            context.SaveChanges();
        }
    }
}