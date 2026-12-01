namespace TwitterClone.Domain.Entities
{
    public class FriendRequestNotification : Notification
    {
        public FriendRequestNotification(
            Guid recipientUserId,
            Guid requestedByUserId)
            : base(recipientUserId, requestedByUserId, "FriendRequest")
        {
        }

        public override string GetMessage()
        {
            return $"User {TriggeredByUserId} sent you a friend request.";
        }
    }
}