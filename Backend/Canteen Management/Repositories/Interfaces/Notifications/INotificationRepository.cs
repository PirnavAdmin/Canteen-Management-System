using CanteenManagement.API.DTOs.Notifications;
using CanteenManagement.API.Models.Common;

namespace CanteenManagement.API.Repositories.Interfaces.Notifications
{
    public interface INotificationRepository
    {
        Task<Notification> CreateNotificationAsync(Notification notification);
        Task<(IEnumerable<Notification> items, int totalCount)> GetNotificationsAsync(int campusId, int? userId, string? role, int? outletId, NotificationQueryParameters query);
        Task<NotificationCountDto> GetUnreadCountsAsync(int campusId, int? userId, string? role, int? outletId);
        Task<bool> MarkAsReadAsync(long notificationId, int? userId);
        Task<int> MarkAllAsReadAsync(int campusId, int? userId, string? role, int? outletId);
        Task<bool> DeleteNotificationAsync(long notificationId, int? userId);
        Task<int> ClearAllNotificationsAsync(int campusId, int? userId, string? role, int? outletId);
    }
}
