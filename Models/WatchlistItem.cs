using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cinekoma.Models
{
    // Represents the user's current watching progress for a media item
    public enum WatchStatus
    {
        [Display(Name = "Plan to Watch")]
        PlanToWatch,

        [Display(Name = "Watching")]
        Watching,

        [Display(Name = "Completed")]
        Completed,

        [Display(Name = "Dropped")]
        Dropped
    }

    // Represents an entry in a user's personal watchlist
    public class WatchlistItem
    {
        // Primary Key
        public int Id { get; set; }

        [Required(ErrorMessage = "Watch status is required.")]
        [Display(Name = "Status")]
        public WatchStatus Status { get; set; } = WatchStatus.PlanToWatch;

        [Display(Name = "Added Date")]
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        // --- FOREIGN KEYS & NAVIGATION PROPERTIES ---

        // 1. Relationship with MediaItem (Which movie/series/anime is in the watchlist)
        [Required]
        public int MediaItemId { get; set; }
        public MediaItem? MediaItem { get; set; }

        // 2. Relationship with AppUser (Owner of this watchlist entry)
        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public AppUser? User { get; set; }
    }
}