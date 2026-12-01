using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Infrastructure.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private List<Notification> _notifications = new List<Notification>();

        public Notification AddNotification(Notification notification)
        {
            _notifications.Add(notification);
            return notification;
        }

        public bool DeleteNotification(Notification notification)
        {
            return _notifications.Remove(notification);
        }

        public Notification? GetNotificationById(Guid id)
        {
            return _notifications.SingleOrDefault(n => n.Id == id);
        }

        public List<Notification> GetAllNotifications()
        {
            return _notifications;
        }
    }
}