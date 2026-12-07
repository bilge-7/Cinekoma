using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cinekoma.Models
{
    // Represents a user's rating and written review for a specific media item
    public class Review
    {
        // Primary Key
        public int Id { get; set; }

        [Required(ErrorMessage = "Rating is required.")]
        [Range(1, 10, ErrorMessage = "Rating must be between 1 and 10.")]
        [Display(Name = "Rating (1-10)")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "Review comment is required.")]
        [StringLength(1000, ErrorMessage = "Comment cannot exceed 1000 characters.")]
        [Display(Name = "Comment")]
        public string Comment { get; set; } = string.Empty;

        [Display(Name = "Posted Date")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // --- FOREIGN KEYS & NAVIGATION PROPERTIES ---

        // 1. Relationship with MediaItem (Which movie/series/anime is being reviewed)
        [Required]
        public int MediaItemId { get; set; }
        public MediaItem? MediaItem { get; set; }

        // 2. Relationship with AppUser (Who wrote the review)
        // Note: IdentityUser uses 'string' (GUID) as its Primary Key
        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public AppUser? User { get; set; }
    }
}