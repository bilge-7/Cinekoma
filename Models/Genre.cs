using System.ComponentModel.DataAnnotations;

namespace Cinekoma.Models
{
    public class Genre
    {
        // Primary Key 
        public int Id { get; set; }

        [Required(ErrorMessage = "Genre name is required.")]
        [StringLength(50, ErrorMessage = "Genre name can be at most 50 characters.")]
        [Display(Name = "Genre Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "Description can be at most 250 characters.")]
        [Display(Name = "Description")]
        public string? Description { get; set; } // Small description about the genre, optional field

        // --- (1-N) ---
        // A genre can have multiple media items (films, series, anime)
        public ICollection<MediaItem> MediaItems { get; set; } = new List<MediaItem>();
    }
}