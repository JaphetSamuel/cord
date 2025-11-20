using Microsoft.AspNetCore.SignalR;
using cord.Server.DTOs;
using cord.Server.Services;

namespace cord.Server.Hubs
{
    public class ChatHub : Hub
    {
        private readonly IChatService _chatService;

        public ChatHub(IChatService chatService)
        {
            _chatService = chatService;
        }

        // Client calls to join a channel group
        public async Task JoinChannel(Guid channelId, Guid userId)
        {
            await _chatService.JoinChannelAsync(channelId, userId);
            await Groups.AddToGroupAsync(Context.ConnectionId, channelId.ToString());
        }

        public async Task LeaveChannel(Guid channelId, Guid userId)
        {
            await _chatService.LeaveChannelAsync(channelId, userId);
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, channelId.ToString());
        }

        // Client calls to send a message
        public async Task SendMessage(CreateMessageDto dto)
        {
            var saved = await _chatService.SendMessageAsync(dto);
            // Broadcast to channel group
            await Clients.Group(dto.ChannelId.ToString()).SendAsync("ReceiveMessage", saved);
        }
    }
}