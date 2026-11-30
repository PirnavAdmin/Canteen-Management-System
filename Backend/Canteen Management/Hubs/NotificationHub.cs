using CanteenManagement.API.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace CanteenManagement.API.Hubs
{
    [Authorize]
    public class NotificationHub : Hub
    {
        private readonly ILogger<NotificationHub> _logger;

        public NotificationHub(ILogger<NotificationHub> logger)
        {
            _logger = logger;
        }

        public override async Task OnConnectedAsync()
        {
            try
            {
                var userId = Context.User?.ResolveUserId();
                var role = Context.User?.ResolveRole();
                var outletId = Context.User?.ResolveOutletId();

                if (userId.HasValue && userId.Value > 0)
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, $"User_{userId.Value}");
                }

                if (!string.IsNullOrWhiteSpace(role))
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, $"Role_{role}");

                    if (outletId.HasValue && outletId.Value > 0)
                    {
                        await Groups.AddToGroupAsync(Context.ConnectionId, $"Role_{role}_{outletId.Value}");
                    }
                }

                if (outletId.HasValue && outletId.Value > 0)
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, $"Outlet_{outletId.Value}");
                }

                _logger.LogInformation("SignalR client connected: ConnectionId={ConnectionId}, UserId={UserId}, Role={Role}, OutletId={OutletId}",
                    Context.ConnectionId, userId, role, outletId);
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Error resolving user context on SignalR connect: {Message}", ex.Message);
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _logger.LogInformation("SignalR client disconnected: ConnectionId={ConnectionId}", Context.ConnectionId);
            await base.OnDisconnectedAsync(exception);
        }

        public async Task JoinOutletGroup(int outletId)
        {
            if (outletId > 0)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"Outlet_{outletId}");
                var role = Context.User?.ResolveRole();
                if (!string.IsNullOrWhiteSpace(role))
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, $"Role_{role}_{outletId}");
                }
            }
        }

        public async Task LeaveOutletGroup(int outletId)
        {
            if (outletId > 0)
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Outlet_{outletId}");
                var role = Context.User?.ResolveRole();
                if (!string.IsNullOrWhiteSpace(role))
                {
                    await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Role_{role}_{outletId}");
                }
            }
        }
    }
}
