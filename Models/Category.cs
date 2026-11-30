
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DMS.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign key to ApplicationUser
        [Required]
        public string UserId { get; set; } = string.Empty;

        // Navigation property
        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }

        // Navigation property
        public ICollection<Document> Documents { get; set; }
            = new List<Document>();
    }
}
