using Microsoft.EntityFrameworkCore;
using cord.Server.Data;
using cord.Server.DTOs;
using cord.Server.Models;

namespace cord.Server.Services
{
    public class ChatService : IChatService
    {
        private readonly ApplicationDbContext _db;

        public ChatService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<MessageDto> SendMessageAsync(CreateMessageDto dto)
        {
            // Simple validation
            var channel = await _db.Channels.FindAsync(dto.ChannelId)
                ?? throw new InvalidOperationException("Channel not found.");
            var sender = await _db.Users.FindAsync(dto.SenderId)
                ?? throw new InvalidOperationException("Sender not found.");

            var message = new Message
            {
                ChannelId = dto.ChannelId,
                SenderId = dto.SenderId,
                Content = dto.Content,
                CreatedAt = DateTime.UtcNow
            };

            _db.Messages.Add(message);
            await _db.SaveChangesAsync();

            return new MessageDto(message.Id, message.ChannelId, message.SenderId, sender.UserName, message.Content, message.CreatedAt);
        }

        public async Task JoinChannelAsync(Guid channelId, Guid userId)
        {
            var exists = await _db.ChannelMembers.AnyAsync(cm => cm.ChannelId == channelId && cm.UserId == userId);
            if (!exists)
            {
                _db.ChannelMembers.Add(new ChannelMember { ChannelId = channelId, UserId = userId });
                await _db.SaveChangesAsync();
            }
        }

        public async Task LeaveChannelAsync(Guid channelId, Guid userId)
        {
            var membership = await _db.ChannelMembers.FirstOrDefaultAsync(cm => cm.ChannelId == channelId && cm.UserId == userId);
            if (membership != null)
            {
                _db.ChannelMembers.Remove(membership);
                await _db.SaveChangesAsync();
            }
        }
    }
}