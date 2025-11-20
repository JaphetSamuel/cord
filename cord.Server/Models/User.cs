using System.Collections.Generic;

namespace cord.Server.Models
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string UserName { get; set; } = string.Empty;

        public ICollection<ChannelMember> ChannelMemberships { get; set; } = new List<ChannelMember>();
        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}