using SharPaz.AI.Application.Dtos.AISearch;
using SharPaz.AI.Application.Enums.AISearch;
using SharPaz.AI.DataAccess.Entities.AISearch;

namespace SharPaz.AI.Application.Mappers.AISearch;

public static class AISearchIndexingMapper
{
    public static AISearchIndexingDto ToDto(this AISearchIndexingEntity entity)
    {
        return new AISearchIndexingDto
        {
            Id = entity.Id,
            AISearchId = entity.AISearchId,
            DocumentId = entity.DocumentId,
            DocumentName = entity.DocumentName,
            Status = Enum.Parse<AISearchIndexingStatusEnum>(entity.Status, ignoreCase: true),
            PageCount = entity.PageCount,
            ChunkCount = entity.ChunkCount,
            ErrorMessage = entity.ErrorMessage,
            CreatedAt = entity.CreatedAt,
        };
    }

    public static AISearchIndexingEntity ToEntity(this AISearchIndexingDto dto)
    {
        return new AISearchIndexingEntity
        {
            Id = dto.Id,
            AISearchId = dto.AISearchId,
            DocumentId = dto.DocumentId,
            DocumentName = dto.DocumentName,
            Status = dto.Status.ToString(),
            PageCount = dto.PageCount,
            ChunkCount = dto.ChunkCount,
            ErrorMessage = dto.ErrorMessage,
            CreatedAt = dto.CreatedAt,
        };
    }
}
