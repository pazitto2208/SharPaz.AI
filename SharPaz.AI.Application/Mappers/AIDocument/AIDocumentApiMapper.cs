using SharPaz.AI.Application.Dtos.AIDocument;
using SharPaz.AI.DataAccess.Entities.AIDocument;

namespace SharPaz.AI.Application.Mappers.AIDocument;

public static class AIDocumentApiMapper
{
    public static AIDocumentApiDto ToDto(this AIDocumentApiEntity entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        ApiType = entity.ApiType,
        IsActive = entity.IsActive,
        Endpoint = entity.Endpoint,
        ApiKey = entity.ApiKey,
        CreatedAt = entity.CreatedAt
    };

    public static AIDocumentApiEntity ToEntity(this AIDocumentApiDto dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name,
        ApiType = dto.ApiType,
        IsActive = dto.IsActive,
        Endpoint = dto.Endpoint,
        ApiKey = dto.ApiKey,
        CreatedAt = dto.CreatedAt
    };
}
