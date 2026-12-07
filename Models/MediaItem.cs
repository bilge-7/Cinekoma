using System.ComponentModel.DataAnnotations;

namespace Cinekoma.Models
{
    // MediaType enum defines the type of media content (Film, Series, Anime)
    public enum MediaType
    {
        Film,
        Series,
        Anime
    }

    public class MediaItem
    {
        // Primary Key 
        public int Id { get; set; }

        [Required(ErrorMessage = "It's have to be filled.")]
        [StringLength(150, ErrorMessage = "Title can be at most 150 characters.")]
        [Display(Name = "Content Name")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description field is required.")]
        [StringLength(1000, ErrorMessage = "Description can be at most 1000 characters.")]
        [Display(Name = "Subject / Description")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Release year is required.")]
        [Range(1900, 2100, ErrorMessage = "Please enter a valid year (1900-2100).")]
        [Display(Name = "Release Year")]
        public int ReleaseYear { get; set; }

        [Required(ErrorMessage = "Content type must be selected.")]
        [Display(Name = "Type (Film/Series/Anime)")]
        public MediaType MediaType { get; set; }

        [Display(Name = "Poster URL")]
        public string? PosterUrl { get; set; } // Question mark indicates that this field is optional (nullable)

        // --- RELATIONSHIPS (FOREIGN KEYS) ---

        // 1. Category / Type (Genre) Relationship
        [Required(ErrorMessage = "Genre is required.")]
        [Display(Name = "Genre")]
        public int GenreId { get; set; }
        public Genre? Genre { get; set; } // Navigation Property

        // 2. Creator Relationship
        [Required(ErrorMessage = "Creator selection is required.")]
        [Display(Name = "Creator")]
        public int CreatorId { get; set; }
        public Creator? Creator { get; set; } // Navigation Property

        // 3. Reviews and Watchlist Items (1-N Relationship)
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<WatchlistItem> WatchlistItems { get; set; } = new List<WatchlistItem>();
    }
}