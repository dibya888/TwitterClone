namespace TwitterClone.Domain.Entities
{
    public class LikeNotification : Notification
    {
        public Guid TweetId { get; private set; }

        public LikeNotification(
            Guid recipientUserId,
            Guid likedByUserId,
            Guid tweetId)
            : base(recipientUserId, likedByUserId, "Like")
        {
            TweetId = tweetId;
        }

        public override string GetMessage()
        {
            return $"User {TriggeredByUserId} liked your tweet: {TweetId}";
        }
    }
}