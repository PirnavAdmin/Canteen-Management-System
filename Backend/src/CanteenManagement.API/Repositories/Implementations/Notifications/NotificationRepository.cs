using CanteenManagement.API.Data;
using CanteenManagement.API.DTOs.Notifications;
using CanteenManagement.API.Models.Common;
using CanteenManagement.API.Repositories.Interfaces.Notifications;
using Microsoft.EntityFrameworkCore;

namespace CanteenManagement.API.Repositories.Implementations.Notifications
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly AppDbContext _context;

        public NotificationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Notification> CreateNotificationAsync(Notification notification)
        {
            notification.CreatedAt = DateTime.UtcNow;
            await _context.Notifications.AddAsync(notification);
            await _context.SaveChangesAsync();
            return notification;
        }

        private IQueryable<Notification> BuildUserScopeQuery(int campusId, int? userId, string? role, int? outletId)
        {
            var query = _context.Notifications
                .AsNoTracking()
                .Include(n => n.Outlet)
                .Where(n => n.CampusId == campusId);

            var normalizedRole = (role ?? string.Empty).Trim();
            var isAdmin = string.Equals(normalizedRole, "Admin", StringComparison.OrdinalIgnoreCase);

            if (isAdmin)
            {
                // Admin can view all notifications
                return query;
            }

            query = query.Where(n =>
                (userId.HasValue && n.UserId == userId.Value) ||
                (n.UserId == null && (
                    string.IsNullOrEmpty(n.TargetRole) ||
                    n.TargetRole == "All" ||
                    n.TargetRole == normalizedRole ||
                    (n.TargetRole == "Customer" && (normalizedRole == "Student" || normalizedRole == "Faculty" || normalizedRole == "Customer")) ||
                    (n.TargetRole == "Staff" && normalizedRole == "Staff" && (!n.OutletId.HasValue || (outletId.HasValue && n.OutletId == outletId.Value))) ||
                    (n.TargetRole == "Cashier" && normalizedRole == "Cashier" && (!n.OutletId.HasValue || (outletId.HasValue && n.OutletId == outletId.Value)))
                ))
            );

            return query;
        }

        public async Task<(IEnumerable<Notification> items, int totalCount)> GetNotificationsAsync(
            int campusId, int? userId, string? role, int? outletId, NotificationQueryParameters queryParams)
        {
            var query = BuildUserScopeQuery(campusId, userId, role, outletId);

            if (!string.IsNullOrWhiteSpace(queryParams.Category) && !queryParams.Category.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(n => n.Category.ToLower() == queryParams.Category.Trim().ToLower());
            }

            if (queryParams.UnreadOnly == true)
            {
                query = query.Where(n => !n.IsRead);
            }

            if (queryParams.OutletId.HasValue && queryParams.OutletId.Value > 0)
            {
                query = query.Where(n => n.OutletId == null || n.OutletId == queryParams.OutletId.Value);
            }

            var totalCount = await query.CountAsync();

            var page = queryParams.Page > 0 ? queryParams.Page : 1;
            var pageSize = queryParams.PageSize > 0 && queryParams.PageSize <= 100 ? queryParams.PageSize : 20;

            var items = await query
                .OrderByDescending(n => n.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<NotificationCountDto> GetUnreadCountsAsync(int campusId, int? userId, string? role, int? outletId)
        {
            var baseQuery = BuildUserScopeQuery(campusId, userId, role, outletId).Where(n => !n.IsRead);

            var unreadCategories = await baseQuery
                .Select(n => n.Category)
                .ToListAsync();

            var result = new NotificationCountDto
            {
                TotalUnread = unreadCategories.Count,
                OrderUnread = unreadCategories.Count(c => string.Equals(c, "Order", StringComparison.OrdinalIgnoreCase)),
                InventoryUnread = unreadCategories.Count(c => string.Equals(c, "Inventory", StringComparison.OrdinalIgnoreCase)),
                FeedbackUnread = unreadCategories.Count(c => string.Equals(c, "Feedback", StringComparison.OrdinalIgnoreCase)),
                SystemUnread = unreadCategories.Count(c => string.Equals(c, "System", StringComparison.OrdinalIgnoreCase))
            };

            return result;
        }
                SystemUnread = counts.FirstOrDefault(c => c.Category.Equals("System", StringComparison.OrdinalIgnoreCase) || c.Category.Equals("Menu", StringComparison.OrdinalIgnoreCase))?.Count ?? 0
            };

            return result;
        }

        public async Task<bool> MarkAsReadAsync(long notificationId, int? userId)
        {
            var notif = await _context.Notifications.FirstOrDefaultAsync(n => n.NotificationId == notificationId);
            if (notif == null) return false;

            notif.IsRead = true;
            notif.ReadAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> MarkAllAsReadAsync(int campusId, int? userId, string? role, int? outletId)
        {
            var unread = await BuildUserScopeQuery(campusId, userId, role, outletId)
                .Where(n => !n.IsRead)
                .ToListAsync();

            if (!unread.Any()) return 0;

            var now = DateTime.UtcNow;
            foreach (var n in unread)
            {
                n.IsRead = true;
                n.ReadAt = now;
            }

            await _context.SaveChangesAsync();
            return unread.Count;
        }

        public async Task<bool> DeleteNotificationAsync(long notificationId, int? userId)
        {
            var notif = await _context.Notifications.FirstOrDefaultAsync(n => n.NotificationId == notificationId);
            if (notif == null) return false;

            _context.Notifications.Remove(notif);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> ClearAllNotificationsAsync(int campusId, int? userId, string? role, int? outletId)
        {
            var list = await BuildUserScopeQuery(campusId, userId, role, outletId).ToListAsync();
            if (!list.Any()) return 0;

            _context.Notifications.RemoveRange(list);
            await _context.SaveChangesAsync();
            return list.Count;
        }
    }
}
