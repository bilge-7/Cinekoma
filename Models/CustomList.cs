using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cinekoma.Models
{
    // Represents a user-created custom collection 
    public class CustomList
    {
        // Primary Key
        public int Id { get; set; }

        [Required(ErrorMessage = "List name is required.")]
        [StringLength(100, ErrorMessage = "List name cannot exceed 100 characters.")]
        [Display(Name = "List Name")]
        public string ListName { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Display(Name = "Created Date")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // --- FOREIGN KEYS & NAVIGATION PROPERTIES ---

        // 1. Relationship with AppUser (Owner of this custom list)
        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public AppUser? User { get; set; }

        // 2. Many-to-Many Relationship with MediaItem (Items included in this list)
        // EF Core will automatically create a join table in the database for this relationship
        public ICollection<MediaItem> MediaItems { get; set; } = new List<MediaItem>();
    }
}