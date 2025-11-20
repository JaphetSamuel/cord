using System.Collections.Generic;

namespace cord.Server.Models
{
    public class Channel
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public bool IsPrivate { get; set; } = false;

        public ICollection<ChannelMember> Members { get; set; } = new List<ChannelMember>();
        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}