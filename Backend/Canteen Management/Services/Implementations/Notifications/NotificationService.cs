using CanteenManagement.API.DTOs.Notifications;
using CanteenManagement.API.Hubs;
using CanteenManagement.API.Models.Common;
using CanteenManagement.API.Repositories.Interfaces.Notifications;
using CanteenManagement.API.Services.Interfaces.Notifications;
using Microsoft.AspNetCore.SignalR;

namespace CanteenManagement.API.Services.Implementations.Notifications
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _repository;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(
            INotificationRepository repository,
            IHubContext<NotificationHub> hubContext,
            ILogger<NotificationService> logger)
        {
            _repository = repository;
            _hubContext = hubContext;
            _logger = logger;
        }

        public async Task<NotificationDto> SendNotificationAsync(CreateNotificationDto dto)
        {
            var entity = new Notification
            {
                CampusId = dto.CampusId > 0 ? dto.CampusId : 1,
                UserId = dto.UserId,
                TargetRole = dto.TargetRole,
                OutletId = dto.OutletId,
                Title = dto.Title.Trim(),
                Message = dto.Message.Trim(),
                Category = string.IsNullOrWhiteSpace(dto.Category) ? "Order" : dto.Category.Trim(),
                Type = string.IsNullOrWhiteSpace(dto.Type) ? "Info" : dto.Type.Trim(),
                ActionUrl = dto.ActionUrl,
                EntityId = dto.EntityId,
                EntityType = dto.EntityType,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            var saved = await _repository.CreateNotificationAsync(entity);
            var resultDto = MapToDto(saved);

            // Real-time Push via SignalR Hub
            try
            {
                if (dto.UserId.HasValue && dto.UserId.Value > 0)
                {
                    await _hubContext.Clients.Group($"User_{dto.UserId.Value}").SendAsync("ReceiveNotification", resultDto);
                }
                else if (!string.IsNullOrWhiteSpace(dto.TargetRole))
                {
                    if (dto.OutletId.HasValue && dto.OutletId.Value > 0)
                    {
                        await _hubContext.Clients.Group($"Role_{dto.TargetRole}_{dto.OutletId.Value}").SendAsync("ReceiveNotification", resultDto);
                        await _hubContext.Clients.Group($"Outlet_{dto.OutletId.Value}").SendAsync("ReceiveNotification", resultDto);
                    }
                    else
                    {
                        await _hubContext.Clients.Group($"Role_{dto.TargetRole}").SendAsync("ReceiveNotification", resultDto);
                    }
                }
                else if (dto.OutletId.HasValue && dto.OutletId.Value > 0)
                {
                    await _hubContext.Clients.Group($"Outlet_{dto.OutletId.Value}").SendAsync("ReceiveNotification", resultDto);
                }
                else
                {
                    await _hubContext.Clients.All.SendAsync("ReceiveNotification", resultDto);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning("SignalR push failed for notification {Id}: {Message}", saved.NotificationId, ex.Message);
            }

            return resultDto;
        }

        public async Task<NotificationDto> NotifyUserAsync(int userId, string title, string message, string category = "Order", string type = "Info", string? actionUrl = null, string? entityId = null, string? entityType = null, int campusId = 1)
        {
            return await SendNotificationAsync(new CreateNotificationDto
            {
                CampusId = campusId,
                UserId = userId,
                Title = title,
                Message = message,
                Category = category,
                Type = type,
                ActionUrl = actionUrl,
                EntityId = entityId,
                EntityType = entityType
            });
        }

        public async Task<NotificationDto> NotifyOutletAsync(int outletId, string targetRole, string title, string message, string category = "Order", string type = "Info", string? actionUrl = null, string? entityId = null, string? entityType = null, int campusId = 1)
        {
            return await SendNotificationAsync(new CreateNotificationDto
            {
                CampusId = campusId,
                OutletId = outletId,
                TargetRole = targetRole,
                Title = title,
                Message = message,
                Category = category,
                Type = type,
                ActionUrl = actionUrl,
                EntityId = entityId,
                EntityType = entityType
            });
        }

        public async Task<NotificationDto> NotifyRoleAsync(string targetRole, string title, string message, string category = "System", string type = "Info", string? actionUrl = null, string? entityId = null, string? entityType = null, int campusId = 1)
        {
            return await SendNotificationAsync(new CreateNotificationDto
            {
                CampusId = campusId,
                TargetRole = targetRole,
                Title = title,
                Message = message,
                Category = category,
                Type = type,
                ActionUrl = actionUrl,
                EntityId = entityId,
                EntityType = entityType
            });
        }

        public async Task<NotificationDto> NotifyAdminsAsync(int campusId, string title, string message, string category = "System", string type = "Info", string? actionUrl = null, string? entityId = null, string? entityType = null)
        {
            return await SendNotificationAsync(new CreateNotificationDto
            {
                CampusId = campusId,
                TargetRole = "Admin",
                Title = title,
                Message = message,
                Category = category,
                Type = type,
                ActionUrl = actionUrl,
                EntityId = entityId,
                EntityType = entityType
            });
        }

        public async Task<NotificationDto> BroadcastAsync(int campusId, string title, string message, string category = "System", string type = "Info", string? actionUrl = null)
        {
            return await SendNotificationAsync(new CreateNotificationDto
            {
                CampusId = campusId,
                TargetRole = "All",
                Title = title,
                Message = message,
                Category = category,
                Type = type,
                ActionUrl = actionUrl
            });
        }

        public async Task<(IEnumerable<NotificationDto> items, int totalCount)> GetNotificationsAsync(int campusId, int? userId, string? role, int? outletId, NotificationQueryParameters query)
        {
            var (items, totalCount) = await _repository.GetNotificationsAsync(campusId, userId, role, outletId, query);
            return (items.Select(MapToDto).ToList(), totalCount);
        }

        public async Task<NotificationCountDto> GetUnreadCountsAsync(int campusId, int? userId, string? role, int? outletId)
        {
            return await _repository.GetUnreadCountsAsync(campusId, userId, role, outletId);
        }

        public async Task<bool> MarkAsReadAsync(long notificationId, int? userId)
        {
            return await _repository.MarkAsReadAsync(notificationId, userId);
        }

        public async Task<int> MarkAllAsReadAsync(int campusId, int? userId, string? role, int? outletId)
        {
            return await _repository.MarkAllAsReadAsync(campusId, userId, role, outletId);
        }

        public async Task<bool> DeleteNotificationAsync(long notificationId, int? userId)
        {
            return await _repository.DeleteNotificationAsync(notificationId, userId);
        }

        public async Task<int> ClearAllNotificationsAsync(int campusId, int? userId, string? role, int? outletId)
        {
            return await _repository.ClearAllNotificationsAsync(campusId, userId, role, outletId);
        }

        private static NotificationDto MapToDto(Notification n)
        {
            return new NotificationDto
            {
                Id = n.NotificationId,
                CampusId = n.CampusId,
                UserId = n.UserId,
                TargetRole = n.TargetRole,
                OutletId = n.OutletId,
                OutletName = n.Outlet?.Name,
                Title = n.Title,
                Message = n.Message,
                Category = n.Category,
                Type = n.Type,
                ActionUrl = n.ActionUrl,
                EntityId = n.EntityId,
                EntityType = n.EntityType,
                IsRead = n.IsRead,
                ReadAt = n.ReadAt,
                CreatedAt = n.CreatedAt,
                TimeAgo = FormatTimeAgo(n.CreatedAt)
            };
        }

        private static string FormatTimeAgo(DateTime dt)
        {
            var span = DateTime.UtcNow - dt;
            if (span.TotalSeconds < 60) return "Just now";
            if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes}m ago";
            if (span.TotalHours < 24) return $"{(int)span.TotalHours}h ago";
            if (span.TotalDays < 7) return $"{(int)span.TotalDays}d ago";
            return dt.ToString("MMM dd, yyyy");
        }
    }
}
