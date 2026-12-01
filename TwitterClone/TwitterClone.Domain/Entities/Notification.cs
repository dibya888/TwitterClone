namespace TwitterClone.Domain.Entities
{
    public abstract class Notification : BaseEntity
    {
        public Guid RecipientUserId { get; private set; }
        public Guid TriggeredByUserId { get; private set; }
        public string Type { get; private set; }
        public bool IsRead { get; private set; }

        protected Notification(
            Guid recipientUserId,
            Guid triggeredByUserId,
            string type) : base(Guid.NewGuid())
        {
            RecipientUserId = recipientUserId;
            TriggeredByUserId = triggeredByUserId;
            Type = type;
        }

        public void MarkAsRead()
        {
            IsRead = true;
        }

        public abstract string GetMessage();
    }
}