namespace TwitterClone.Application.Dtos
{
    public class CreateCommentDto
    {
        public required Guid AuthorId { get; set; }
        public required Guid TweetId { get; set; }
        public required string Content { get; set; }
    }
}