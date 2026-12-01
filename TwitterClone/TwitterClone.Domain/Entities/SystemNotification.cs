namespace TwitterClone.Domain.Entities
{
    public class SystemNotification : Notification
    {
        private readonly string _message;

        public SystemNotification(
            Guid recipientUserId,
            Guid triggeredByUserId,
            string message)
            : base(recipientUserId, triggeredByUserId, "System")
        {
            _message = message;
        }

        public override string GetMessage()
        {
            return _message;
        }
    }
}