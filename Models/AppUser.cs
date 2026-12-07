using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Cinekoma.Models
{
    // Inherits from IdentityUser to include built-in authentication fields (Email, PasswordHash, UserName, etc.)
    public class AppUser : IdentityUser
    {
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Bio cannot exceed 500 characters.")]
        [Display(Name = "Profile Bio")]
        public string? Bio { get; set; }

        [Display(Name = "Joined Date")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // --- NAVIGATION PROPERTIES (1-to-Many Relationships) ---

        // Reviews written by this user
        public ICollection<Review> Reviews { get; set; } = new List<Review>();

        // Watchlist entries belonging to this user
        public ICollection<WatchlistItem> WatchlistItems { get; set; } = new List<WatchlistItem>();

        // Custom collections created by this user
        public ICollection<CustomList> CustomLists { get; set; } = new List<CustomList>();
    }
}