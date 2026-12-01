namespace TwitterClone.Domain.Entities
{
    public class Comment : BaseEntity
    {
        private Guid _authorId;
        private Guid _tweetId;
        private string _content;

        public Comment(Guid authorId, Guid tweetId, string content)
            : base(Guid.NewGuid())
        {
            _authorId = authorId;
            _tweetId = tweetId;
            UpdateContent(content);
        }

        public Guid AuthorId => _authorId;

        public Guid TweetId => _tweetId;

        public string Content => _content;

        public void UpdateContent(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                throw new ArgumentException(
                    "Comment content cannot be empty.");
            }

            _content = content;
        }
    }
}