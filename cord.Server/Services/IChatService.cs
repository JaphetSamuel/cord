using System.Threading.Tasks;
using cord.Server.DTOs;

namespace cord.Server.Services
{
    public interface IChatService
    {
        Task<MessageDto> SendMessageAsync(CreateMessageDto dto);
        Task JoinChannelAsync(Guid channelId, Guid userId);
        Task LeaveChannelAsync(Guid channelId, Guid userId);
    }
}