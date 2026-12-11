using SharPaz.AI.Application.Dtos.Conversation;
using SharPaz.AI.DataAccess.Entities.Conversation;

namespace SharPaz.AI.Application.Mappers.Conversation
{
    public static class ConversationMapper
    {
        public static ConversationDto ToDto(this ConversationEntity entity) => new()
        {
            Id = entity.Id,
            AgentName = entity.AgentName,
            Title = entity.Title,
            UpdatedAt = entity.UpdatedAt,
            BlobContainerName = entity.BlobContainerName,
            BlobPath = entity.BlobPath,
            CreatedAt = entity.CreatedAt,
        };
    }
}