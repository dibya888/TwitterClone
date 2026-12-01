using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Services
{
    public class MessageService : IMessageService
    {
        private readonly IMessageRepository _messageRepository;
        private readonly IUserRepository _userRepository;

        public MessageService(
            IMessageRepository messageRepository,
            IUserRepository userRepository)
        {
            _messageRepository = messageRepository;
            _userRepository = userRepository;
        }

        public MessageDto? SendMessage(CreateMessageDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Content) ||
                dto.SenderId == dto.ReceiverId)
            {
                return null;
            }

            var sender = _userRepository.GetUserById(dto.SenderId);
            var receiver = _userRepository.GetUserById(dto.ReceiverId);

            if (sender == null || receiver == null)
            {
                return null;
            }

            var message = new Message(
                dto.SenderId,
                dto.ReceiverId,
                dto.Content);

            return MapToDto(_messageRepository.AddMessage(message));
        }

        public MessageDto? GetMessageById(Guid id)
        {
            var message = _messageRepository.GetMessageById(id);

            return message == null ? null : MapToDto(message);
        }

        public List<MessageDto> GetAllMessages(
            Guid? senderId,
            Guid? receiverId)
        {
            return _messageRepository.GetAllMessages()
                .Where(m =>
                    (senderId == null || m.SenderId == senderId) &&
                    (receiverId == null || m.ReceiverId == receiverId))
                .Select(MapToDto)
                .ToList();
        }

        public List<MessageDto> GetConversation(
            Guid userId,
            Guid otherUserId)
        {
            return _messageRepository.GetAllMessages()
                .Where(m =>
                    (m.SenderId == userId && m.ReceiverId == otherUserId) ||
                    (m.SenderId == otherUserId && m.ReceiverId == userId))
                .OrderBy(m => m.CreatedAt)
                .Select(MapToDto)
                .ToList();
        }

        public MessageDto? UpdateMessage(Guid id, UpdateMessageDto dto)
        {
            var message = _messageRepository.GetMessageById(id);

            if (message == null || string.IsNullOrWhiteSpace(dto.Content))
            {
                return null;
            }

            message.UpdateContent(dto.Content);

            return MapToDto(_messageRepository.UpdateMessage(message));
        }

        public bool MarkMessageAsRead(Guid id)
        {
            var message = _messageRepository.GetMessageById(id);

            if (message == null)
            {
                return false;
            }

            message.IsRead = true;
            _messageRepository.UpdateMessage(message);

            return true;
        }

        public bool DeleteMessage(Guid id)
        {
            var message = _messageRepository.GetMessageById(id);

            if (message == null)
            {
                return false;
            }

            return _messageRepository.DeleteMessage(message);
        }

        private static MessageDto MapToDto(Message message)
        {
            return new MessageDto
            {
                Id = message.Id,
                SenderId = message.SenderId,
                ReceiverId = message.ReceiverId,
                Content = message.Content,
                CreatedAt = message.CreatedAt,
                IsRead = message.IsRead
            };
        }
    }
}