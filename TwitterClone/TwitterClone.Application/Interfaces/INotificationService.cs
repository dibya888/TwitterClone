using TwitterClone.Application.Dtos;

namespace TwitterClone.Application.Interfaces
{
    public interface INotificationService
    {
        NotificationDto? GetNotificationById(Guid id);

        List<NotificationDto> GetNotifications(
            Guid? userId,
            string? type,
            bool? isRead);

        NotificationDto? CreateNotification(CreateNotificationDto dto);
        bool MarkNotificationAsRead(Guid id);
        int MarkAllNotificationsAsRead(Guid userId);
        bool DeleteNotification(Guid id);
    }
}