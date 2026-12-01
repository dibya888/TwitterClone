using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Infrastructure.Repositories
{
    public class MessageRepository : IMessageRepository
    {
        private List<Message> _messages = new List<Message>();

        public Message AddMessage(Message message)
        {
            _messages.Add(message);
            return message;
        }

        public Message UpdateMessage(Message message)
        {
            _messages.RemoveAll(m => m.Id == message.Id);
            _messages.Add(message);
            return message;
        }

        public bool DeleteMessage(Message message)
        {
            return _messages.Remove(message);
        }

        public Message? GetMessageById(Guid id)
        {
            return _messages.SingleOrDefault(m => m.Id == id);
        }

        public List<Message> GetAllMessages()
        {
            return _messages;
        }
    }
}