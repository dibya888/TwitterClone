namespace TwitterClone.Domain.Entities
{
    public class Retweet : BaseEntity
    {
        private Guid _userId;
        private Guid _tweetId;
        private string _content;

        public Retweet(Guid userId, Guid tweetId, string content)
            : base(Guid.NewGuid())
        {
            _userId = userId;
            _tweetId = tweetId;
            UpdateContent(content);
        }

        public static int MaxContentLength => 280;

        public Guid UserId => _userId;

        public Guid TweetId => _tweetId;

        public string Content => _content;

        public void UpdateContent(string content)
        {
            if (content == null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            if (content.Length > MaxContentLength)
            {
                throw new ArgumentException(
                    "Retweet content cannot exceed 280 characters.");
            }

            _content = content;
        }
    }
}