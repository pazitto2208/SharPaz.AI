using SharPaz.AI.Application.Dtos.AIAgent;
using SharPaz.AI.DataAccess.Entities.AIAgent;

namespace SharPaz.AI.Application.Mappers.AIAgent
{
    public static class AIAgentApiMapper
    {
        public static AIAgentApiDto ToDto(this AIAgentApiEntity entity) => new()
        {
            Id = entity.Id,
            Name = entity.Name,
            ApiType = entity.ApiType,
            Endpoint = entity.Endpoint,
            Key = entity.Key,
            CreatedAt = entity.CreatedAt,
        };

        public static AIAgentApiEntity ToEntity(this AIAgentApiDto dto) => new()
        {
            Id = dto.Id,
            Name = dto.Name,
            ApiType = dto.ApiType,
            Endpoint = dto.Endpoint,
            Key = dto.Key,
            CreatedAt = dto.CreatedAt,
        };
    }
}