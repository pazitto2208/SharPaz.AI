using SharPaz.AI.Application.Dtos.AISearch;
using SharPaz.AI.DataAccess.Entities.AISearch;

namespace SharPaz.AI.Application.Mappers.AISearch;

public static class AISearchApiMapper
{
    public static AISearchApiDto ToDto(this AISearchApiEntity entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        ApiType = entity.ApiType,
        Endpoint = entity.Endpoint,
        ApiKey = entity.ApiKey,
        CreatedAt = entity.CreatedAt
    };

    public static AISearchApiEntity ToEntity(this AISearchApiDto dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name,
        ApiType = dto.ApiType,
        Endpoint = dto.Endpoint,
        ApiKey = dto.ApiKey,
        CreatedAt = dto.CreatedAt
    };
}
