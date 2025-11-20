using System;

namespace cord.Server.DTOs
{
    public record MessageDto(Guid Id, Guid ChannelId, Guid SenderId, string SenderName, string Content, DateTime CreatedAt);
}