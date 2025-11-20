namespace cord.Server.DTOs
{
    public record CreateMessageDto(Guid ChannelId, Guid SenderId, string Content);
}