namespace TwitterClone.Application.Dtos
{
    public class CreateNotificationDto
    {
        public required Guid RecipientUserId { get; set; }
        public required Guid TriggeredByUserId { get; set; }
        public required string Type { get; set; }
        public string? Message { get; set; }
        public Guid? TweetId { get; set; }
    }
}