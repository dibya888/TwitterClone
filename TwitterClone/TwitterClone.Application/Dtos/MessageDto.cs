namespace TwitterClone.Application.Dtos
{
    public class MessageDto
    {
        public required Guid Id { get; set; }
        public required Guid SenderId { get; set; }
        public required Guid ReceiverId { get; set; }
        public required string Content { get; set; }
        public required DateTime CreatedAt { get; set; }
        public required bool IsRead { get; set; }
    }
}