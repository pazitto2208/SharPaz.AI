namespace SharPaz.AI.DataAccess.Entities.Conversation
{
    public class ConversationEntity : BaseEntity
    {
        public required string AgentName { get; set; }
        public string? Title { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public required string BlobContainerName { get; set; }
        public required string BlobPath { get; set; }
    }
}