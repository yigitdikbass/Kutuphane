using Business.Abstract;
using Core.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;
using System.Security.Claims;

namespace WebAPI.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly IMessageService _messageService;

        public ChatHub(IMessageService messageService)
        {
            _messageService = messageService;
        }

        private static readonly ConcurrentDictionary<string, string> UserConnections = new();

        public override Task OnConnectedAsync()
        {
            var email = Context.User?.Claims?.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value
                        ?? Context.User?.Identity?.Name;

            if (!string.IsNullOrEmpty(email))
            {
                UserConnections[email] = Context.ConnectionId;
            }

            return base.OnConnectedAsync();
        }

        public async Task SendPrivateMessage(string receiverEmail, string messageText)
        {
            try
            {
                var senderEmail = Context.User?.FindFirst(ClaimTypes.Email)?.Value
                                  ?? Context.User?.FindFirst("email")?.Value
                                  ?? Context.User?.Identity?.Name;

                if (string.IsNullOrEmpty(senderEmail))
                {
                    throw new HubException("Kullanıcı e-postası token'dan okunamadı.");
                }

                var messageCreateDto = new MessageCreateDto
                {
                    SenderEmail = senderEmail,
                    ReceiverEmail = receiverEmail,
                    MessageText = messageText
                };

                var result = await _messageService.SendMessageAsync(messageCreateDto);
                if (!result.Success)
                {
                    throw new HubException($"Servis hatası: {result.Message}");
                }

                var messageDetailDto = new MessageDetailDto
                {
                    SenderEmail = senderEmail,
                    ReceiverEmail = receiverEmail,
                    MessageText = messageText,
                    SendDate = DateTime.Now
                };

                if (UserConnections.TryGetValue(receiverEmail, out var receiverConnectionId))
                {
                    await Clients.Client(receiverConnectionId).SendAsync("ReceiveMessage", messageDetailDto);
                }

                if (UserConnections.TryGetValue(senderEmail, out var senderConnectionId))
                {
                    await Clients.Client(senderConnectionId).SendAsync("ReceiveMessage", messageDetailDto);
                }
            }
            catch (Exception ex)
            {
                throw new HubException($"SUNUCU HATASI: {ex.Message}");
            }
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            var item = UserConnections.FirstOrDefault(x => x.Value == Context.ConnectionId);
            if (!string.IsNullOrEmpty(item.Key))
            {
                UserConnections.TryRemove(item.Key, out _);
            }
            return base.OnDisconnectedAsync(exception);
        }

        public async Task RegisterUser(string email)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, email);
        }
    }
}