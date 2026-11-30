using System.ComponentModel.DataAnnotations;

namespace CanteenManagement.API.DTOs.Notifications
{
    public class NotificationDto
    {
        public long Id { get; set; }
        public int CampusId { get; set; }
        public int? UserId { get; set; }
        public string? TargetRole { get; set; }
        public int? OutletId { get; set; }
        public string? OutletName { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Category { get; set; } = "Order"; // Order, Inventory, Feedback, Menu, System
        public string Type { get; set; } = "Info"; // Info, Success, Warning, Danger
        public string? ActionUrl { get; set; }
        public string? EntityId { get; set; }
        public string? EntityType { get; set; }
        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string TimeAgo { get; set; } = string.Empty;
    }

    public class CreateNotificationDto
    {
        public int CampusId { get; set; } = 1;
        public int? UserId { get; set; }
        public string? TargetRole { get; set; }
        public int? OutletId { get; set; }

        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Message { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Category { get; set; } = "Order";

        [MaxLength(30)]
        public string Type { get; set; } = "Info";

        [MaxLength(255)]
        public string? ActionUrl { get; set; }

        [MaxLength(50)]
        public string? EntityId { get; set; }

        [MaxLength(50)]
        public string? EntityType { get; set; }
    }

    public class NotificationCountDto
    {
        public int TotalUnread { get; set; }
        public int OrderUnread { get; set; }
        public int InventoryUnread { get; set; }
        public int FeedbackUnread { get; set; }
        public int SystemUnread { get; set; }
    }

    public class NotificationQueryParameters
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string? Category { get; set; }
        public bool? UnreadOnly { get; set; }
        public int? OutletId { get; set; }
    }
}
