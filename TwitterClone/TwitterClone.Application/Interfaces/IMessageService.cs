using TwitterClone.Application.Dtos;

namespace TwitterClone.Application.Interfaces
{
    public interface IMessageService
    {
        MessageDto? GetMessageById(Guid id);
        List<MessageDto> GetAllMessages(Guid? senderId, Guid? receiverId);
        List<MessageDto> GetConversation(Guid userId, Guid otherUserId);
        MessageDto? SendMessage(CreateMessageDto dto);
        MessageDto? UpdateMessage(Guid id, UpdateMessageDto dto);
        bool MarkMessageAsRead(Guid id);
        bool DeleteMessage(Guid id);
    }
}