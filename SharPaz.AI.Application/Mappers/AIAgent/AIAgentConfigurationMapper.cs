using SharPaz.AI.Application.Dtos.AIAgent;
using SharPaz.AI.DataAccess.Entities.AIAgent;

namespace SharPaz.AI.Application.Mappers.AIAgent
{
    public static class AIAgentConfigurationMapper
    {
        public static AIAgentConfigurationDto ToDto(this AIAgentConfigurationEntity entity) => new()
        {
            Id = entity.Id,
            AgentName = entity.AgentName,
            IsActive = entity.IsActive,
            ModelId = entity.ModelId,
            AIAgentApiId = entity.AIAgentApiId,
            ContextSize = entity.ContextSize,
            Temperature = entity.Temperature,
            TopP = entity.TopP,
            MaxOutputTokens = entity.MaxOutputTokens,
            PresencePenalty = entity.PresencePenalty,
            TopK = entity.TopK,
            CreatedAt = entity.CreatedAt,
        };

        public static AIAgentConfigurationEntity ToEntity(this AIAgentConfigurationDto dto) => new()
        {
            Id = dto.Id,
            AgentName = dto.AgentName,
            IsActive = dto.IsActive,
            ModelId = dto.ModelId,
            AIAgentApiId = dto.AIAgentApiId,
            ContextSize = dto.ContextSize,
            Temperature = dto.Temperature,
            TopP = dto.TopP,
            MaxOutputTokens = dto.MaxOutputTokens,
            PresencePenalty = dto.PresencePenalty,
            TopK = dto.TopK,
            CreatedAt = dto.CreatedAt,
        };
    }
}