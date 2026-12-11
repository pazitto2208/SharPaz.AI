namespace SharPaz.AI.Application.Dtos.Conversation
{
    public class ConversationDto
    {
        public required Guid Id { get; set; }
        public required string AgentName { get; set; }
        public string? Title { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public required string BlobContainerName { get; set; }
        public required string BlobPath { get; set; }
        public required DateTimeOffset CreatedAt { get; set; }
    }
}