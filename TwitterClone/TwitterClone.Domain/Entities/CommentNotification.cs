namespace TwitterClone.Domain.Entities
{
    public class CommentNotification : Notification
    {
        public CommentNotification(
            Guid recipientUserId,
            Guid commentedByUserId)
            : base(recipientUserId, commentedByUserId, "Comment")
        {
        }

        public override string GetMessage()
        {
            return $"User {TriggeredByUserId} commented on your tweet.";
        }
    }
}