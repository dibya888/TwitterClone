namespace TwitterClone.Application.Dtos
{
    public class NotificationDto
    {
        public required Guid Id { get; set; }
        public required Guid RecipientUserId { get; set; }
        public required Guid TriggeredByUserId { get; set; }
        public required string Type { get; set; }
        public required string Message { get; set; }
        public required bool IsRead { get; set; }
        public required DateTime CreatedAt { get; set; }
        public Guid? TweetId { get; set; }
    }
}