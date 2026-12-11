using SharPaz.AI.Application.Dtos.AIAgent;
using SharPaz.AI.DataAccess.Entities.AIAgent;

namespace SharPaz.AI.Application.Mappers.AIAgent
{
    public static class AIAgentInstructionsMapper
    {
        public static AIAgentInstructionsDto ToDto(this AIAgentInstructionsEntity entity) => new()
        {
            Id = entity.Id,
            Name = entity.Name,
            AgentName = entity.AgentName,
            Text = entity.Text,
            IsActive = entity.IsActive,
            CreatedAt = entity.CreatedAt,
        };

        public static AIAgentInstructionsEntity ToEntity(this AIAgentInstructionsDto dto) => new()
        {
            Id = dto.Id,
            Name = dto.Name,
            AgentName = dto.AgentName,
            Text = dto.Text,
            IsActive = dto.IsActive,
            CreatedAt = dto.CreatedAt,
        };
    }
}