using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CanteenManagement.API.Models.Auth;
using CanteenManagement.API.Models.Outlets;

namespace CanteenManagement.API.Models.Common
{
    [Table("Notifications")]
    public class Notification
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long NotificationId { get; set; }

        public int CampusId { get; set; } = 1;

        public int? UserId { get; set; }

        [MaxLength(50)]
        public string? TargetRole { get; set; } // Customer, Cashier, Staff, Admin, All

        public int? OutletId { get; set; } // Scoped outlet (NULL if campus-wide)

        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "TEXT")]
        public string Message { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Category { get; set; } = "Order"; // Order, Inventory, Feedback, Menu, System

        [Required]
        [MaxLength(30)]
        public string Type { get; set; } = "Info"; // Info, Success, Warning, Danger

        [MaxLength(255)]
        public string? ActionUrl { get; set; }

        [MaxLength(50)]
        public string? EntityId { get; set; }

        [MaxLength(50)]
        public string? EntityType { get; set; } // Order, InventoryItem, StockRequest, FeedbackTicket

        public bool IsRead { get; set; } = false;

        public DateTime? ReadAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [ForeignKey("OutletId")]
        public virtual CanteenOutlet? Outlet { get; set; }
    }
}
