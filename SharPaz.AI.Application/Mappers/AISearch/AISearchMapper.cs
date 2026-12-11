using SharPaz.AI.Application.Dtos.AISearch;
using SharPaz.AI.DataAccess.Entities.AISearch;

namespace SharPaz.AI.Application.Mappers.AISearch;

public static class AISearchMapper
{
    public static AISearchDto ToDto(this AISearchEntity entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        AISearchApiId = entity.AISearchApiId,
        Description = entity.Description,
        VectorDimensions = entity.VectorDimensions,
        CreatedAt = entity.CreatedAt
    };

    public static AISearchEntity ToEntity(this AISearchDto dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name,
        AISearchApiId = dto.AISearchApiId,
        Description = dto.Description,
        VectorDimensions = dto.VectorDimensions,
        CreatedAt = dto.CreatedAt
    };
}
