using SharPaz.AI.Application.Dtos.AIDocument;

namespace SharPaz.AI.Application.Abstractions.AIDocument;

public interface IAIDocumentApiService
{
    Task<AIDocumentApiDto?> GetActiveAsync(CancellationToken cancellationToken = default);
    Task<AIDocumentApiDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<AIDocumentApiDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task InsertOneAsync(AIDocumentApiDto entity, CancellationToken cancellationToken = default);
    Task UpdateOneAsync(AIDocumentApiDto entity, CancellationToken cancellationToken = default);
    Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
