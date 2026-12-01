using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IUserRepository _userRepository;

        public NotificationService(
            INotificationRepository notificationRepository,
            IUserRepository userRepository)
        {
            _notificationRepository = notificationRepository;
            _userRepository = userRepository;
        }

        public NotificationDto? CreateNotification(CreateNotificationDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Type))
            {
                return null;
            }

            var recipient = _userRepository.GetUserById(dto.RecipientUserId);
            var triggeredBy = _userRepository.GetUserById(dto.TriggeredByUserId);

            if (recipient == null || triggeredBy == null)
            {
                return null;
            }

            Notification? notification = dto.Type.Trim().ToLowerInvariant() switch
            {
                "like" when dto.TweetId.HasValue =>
                    new LikeNotification(
                        dto.RecipientUserId,
                        dto.TriggeredByUserId,
                        dto.TweetId.Value),

                "comment" =>
                    new CommentNotification(
                        dto.RecipientUserId,
                        dto.TriggeredByUserId),

                "mention" =>
                    new MentionNotification(
                        dto.RecipientUserId,
                        dto.TriggeredByUserId),

                "friendrequest" =>
                    new FriendRequestNotification(
                        dto.RecipientUserId,
                        dto.TriggeredByUserId),

                "system" when !string.IsNullOrWhiteSpace(dto.Message) =>
                    new SystemNotification(
                        dto.RecipientUserId,
                        dto.TriggeredByUserId,
                        dto.Message),

                _ => null
            };

            if (notification == null)
            {
                return null;
            }

            var createdNotification =
                _notificationRepository.AddNotification(notification);

            return MapToDto(createdNotification);
        }

        public List<NotificationDto> GetNotifications(
            Guid? userId,
            string? type,
            bool? isRead)
        {
            return _notificationRepository.GetAllNotifications()
                .Where(n =>
                    (userId == null || n.RecipientUserId == userId) &&
                    (string.IsNullOrWhiteSpace(type) ||
                     n.Type.Equals(type, StringComparison.OrdinalIgnoreCase)) &&
                    (isRead == null || n.IsRead == isRead))
                .OrderByDescending(n => n.CreatedAt)
                .Select(MapToDto)
                .ToList();
        }

        public NotificationDto? GetNotificationById(Guid id)
        {
            var notification =
                _notificationRepository.GetNotificationById(id);

            return notification == null ? null : MapToDto(notification);
        }

        public bool MarkNotificationAsRead(Guid id)
        {
            var notification =
                _notificationRepository.GetNotificationById(id);

            if (notification == null)
            {
                return false;
            }

            notification.MarkAsRead();
            return true;
        }

        public int MarkAllNotificationsAsRead(Guid userId)
        {
            var notifications = _notificationRepository.GetAllNotifications()
                .Where(n => n.RecipientUserId == userId && !n.IsRead)
                .ToList();

            foreach (var notification in notifications)
            {
                notification.MarkAsRead();
            }

            return notifications.Count;
        }

        public bool DeleteNotification(Guid id)
        {
            var notification =
                _notificationRepository.GetNotificationById(id);

            if (notification == null)
            {
                return false;
            }

            return _notificationRepository.DeleteNotification(notification);
        }

        private static NotificationDto MapToDto(Notification notification)
        {
            return new NotificationDto
            {
                Id = notification.Id,
                RecipientUserId = notification.RecipientUserId,
                TriggeredByUserId = notification.TriggeredByUserId,
                Type = notification.Type,
                Message = notification.GetMessage(),
                IsRead = notification.IsRead,
                CreatedAt = notification.CreatedAt,
                TweetId = notification is LikeNotification likeNotification
                    ? likeNotification.TweetId
                    : null
            };
        }
    }
}