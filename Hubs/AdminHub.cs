using System.Collections.Concurrent;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace SoruCevapPortali.Hubs
{
    [Authorize(Roles = "Admin,Moderator")]
    public class AdminHub : Hub
    {
        private static readonly ConcurrentDictionary<string, string> OnlineAdmins = new();

        public override async Task OnConnectedAsync()
        {
            var userName = Context.User?.Identity?.Name ?? "Yönetici";
            OnlineAdmins[Context.ConnectionId] = userName;
            await Groups.AddToGroupAsync(Context.ConnectionId, "Admins");
            await Clients.Group("Admins").SendAsync("UpdateOnlineCount", OnlineAdmins.Count);
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            OnlineAdmins.TryRemove(Context.ConnectionId, out _);
            await Clients.Group("Admins").SendAsync("UpdateOnlineCount", OnlineAdmins.Count);
            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendAdminAnnouncement(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            var sender = Context.User?.FindFirst("FullName")?.Value
                ?? Context.User?.Identity?.Name
                ?? "Yönetici";

            await Clients.Group("Admins").SendAsync("ReceiveActivity", new
            {
                type = "warning",
                icon = "fa-bullhorn",
                title = $"Yönetici Duyurusu ({sender})",
                message = message.Trim(),
                time = DateTime.Now.ToString("HH:mm:ss")
            });
        }

        public static int GetOnlineCount() => OnlineAdmins.Count;
    }
}
