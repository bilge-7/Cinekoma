using System.ComponentModel.DataAnnotations;

namespace Cinekoma.Models
{
    // Represents a director (for movies/TV series) or an animation studio (for anime)
    public class Creator
    {
        // Primary Key
        public int Id { get; set; }

        [Required(ErrorMessage = "Creator or studio name is required.")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        [Display(Name = "Director / Studio")]
        public string Name { get; set; } = string.Empty;

        [StringLength(60, ErrorMessage = "Country name cannot exceed 60 characters.")]
        [Display(Name = "Country")]
        public string? Country { get; set; }

        [StringLength(1000, ErrorMessage = "Biography cannot exceed 1000 characters.")]
        [Display(Name = "Biography / Info")]
        public string? Bio { get; set; }

        // --- NAVIGATION PROPERTY (1-to-Many Relationship) ---

        // Media items directed or produced by this creator/studio
        public ICollection<MediaItem> MediaItems { get; set; } = new List<MediaItem>();
    }
}