using CanteenManagement.API.DTOs.Notifications;

namespace CanteenManagement.API.Services.Interfaces.Notifications
{
    public interface INotificationService
    {
        Task<NotificationDto> SendNotificationAsync(CreateNotificationDto dto);
        Task<NotificationDto> NotifyUserAsync(int userId, string title, string message, string category = "Order", string type = "Info", string? actionUrl = null, string? entityId = null, string? entityType = null, int campusId = 1);
        Task<NotificationDto> NotifyOutletAsync(int outletId, string targetRole, string title, string message, string category = "Order", string type = "Info", string? actionUrl = null, string? entityId = null, string? entityType = null, int campusId = 1);
        Task<NotificationDto> NotifyRoleAsync(string targetRole, string title, string message, string category = "System", string type = "Info", string? actionUrl = null, string? entityId = null, string? entityType = null, int campusId = 1);
        Task<NotificationDto> NotifyAdminsAsync(int campusId, string title, string message, string category = "System", string type = "Info", string? actionUrl = null, string? entityId = null, string? entityType = null);
        Task<NotificationDto> BroadcastAsync(int campusId, string title, string message, string category = "System", string type = "Info", string? actionUrl = null);
        
        Task<(IEnumerable<NotificationDto> items, int totalCount)> GetNotificationsAsync(int campusId, int? userId, string? role, int? outletId, NotificationQueryParameters query);
        Task<NotificationCountDto> GetUnreadCountsAsync(int campusId, int? userId, string? role, int? outletId);
        Task<bool> MarkAsReadAsync(long notificationId, int? userId);
        Task<int> MarkAllAsReadAsync(int campusId, int? userId, string? role, int? outletId);
        Task<bool> DeleteNotificationAsync(long notificationId, int? userId);
        Task<int> ClearAllNotificationsAsync(int campusId, int? userId, string? role, int? outletId);
    }
}
