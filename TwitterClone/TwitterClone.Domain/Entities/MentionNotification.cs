namespace TwitterClone.Domain.Entities
{
    public class MentionNotification : Notification
    {
        public MentionNotification(
            Guid recipientUserId,
            Guid mentionedByUserId)
            : base(recipientUserId, mentionedByUserId, "Mention")
        {
        }

        public override string GetMessage()
        {
            return $"User {TriggeredByUserId} mentioned you in a tweet.";
        }
    }
}