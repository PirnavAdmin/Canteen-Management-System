using Asp.Versioning;
using CanteenManagement.API.DTOs.Notifications;
using CanteenManagement.API.Helpers;
using CanteenManagement.API.Services.Interfaces.Notifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CanteenManagement.API.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/notifications")]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationsController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetNotifications([FromQuery] NotificationQueryParameters query)
        {
            var campusId = User.ResolveCampusId();
            var userId = User.ResolveUserId();
            var role = User.ResolveRole();
            var outletId = User.ResolveOutletId();

            var (items, totalCount) = await _notificationService.GetNotificationsAsync(
                campusId,
                userId > 0 ? userId : null,
                role,
                outletId,
                query
            );

            return Ok(ApiResponse<object>.SuccessResponse(new
            {
                items,
                totalCount,
                page = query.Page,
                pageSize = query.PageSize
            }));
        }

        [HttpGet("unread-count")]
        public async Task<IActionResult> GetUnreadCounts()
        {
            var campusId = User.ResolveCampusId();
            var userId = User.ResolveUserId();
            var role = User.ResolveRole();
            var outletId = User.ResolveOutletId();

            var counts = await _notificationService.GetUnreadCountsAsync(
                campusId,
                userId > 0 ? userId : null,
                role,
                outletId
            );

            return Ok(ApiResponse<NotificationCountDto>.SuccessResponse(counts));
        }

        [HttpPut("{id}/read")]
        public async Task<IActionResult> MarkAsRead(long id)
        {
            var userId = User.ResolveUserId();
            var success = await _notificationService.MarkAsReadAsync(id, userId > 0 ? userId : null);
            if (!success)
            {
                return NotFound(ApiResponse.ErrorResponse("Notification not found or cannot be modified."));
            }
            return Ok(ApiResponse<object>.SuccessResponse(new { success = true, id }));
        }

        [HttpPut("mark-all-read")]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var campusId = User.ResolveCampusId();
            var userId = User.ResolveUserId();
            var role = User.ResolveRole();
            var outletId = User.ResolveOutletId();

            var count = await _notificationService.MarkAllAsReadAsync(
                campusId,
                userId > 0 ? userId : null,
                role,
                outletId
            );

            return Ok(ApiResponse<object>.SuccessResponse(new { markedCount = count }));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNotification(long id)
        {
            var userId = User.ResolveUserId();
            var success = await _notificationService.DeleteNotificationAsync(id, userId > 0 ? userId : null);
            if (!success)
            {
                return NotFound(ApiResponse.ErrorResponse("Notification not found or cannot be deleted."));
            }
            return Ok(ApiResponse<object>.SuccessResponse(new { success = true, id }));
        }

        [HttpDelete("clear-all")]
        public async Task<IActionResult> ClearAll()
        {
            var campusId = User.ResolveCampusId();
            var userId = User.ResolveUserId();
            var role = User.ResolveRole();
            var outletId = User.ResolveOutletId();

            var deletedCount = await _notificationService.ClearAllNotificationsAsync(
                campusId,
                userId > 0 ? userId : null,
                role,
                outletId
            );

            return Ok(ApiResponse<object>.SuccessResponse(new { deletedCount }));
        }

        [HttpPost("broadcast")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> Broadcast([FromBody] CreateNotificationDto dto)
        {
            var campusId = User.ResolveCampusId();
            dto.CampusId = campusId;
            var result = await _notificationService.SendNotificationAsync(dto);
            return Ok(ApiResponse<NotificationDto>.SuccessResponse(result));
        }
    }
}
