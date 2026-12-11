using SharPaz.AI.Application.Dtos.AISearch;

namespace SharPaz.AI.Application.Abstractions.AISearch;

public interface IAISearchIndexingService
{
    Task<AISearchIndexingDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<AISearchIndexingDto>> GetAllByDocumentIdAsync(Guid aiSearchId, Guid documentId, CancellationToken cancellationToken = default);
    Task<List<AISearchIndexingDto>> GetLatestByDocumentIdAsync(Guid aiSearchId, Guid documentId, CancellationToken cancellationToken = default);
    Task<List<AISearchIndexingDto>> GetAllLatestAsync(Guid aiSearchId, CancellationToken cancellationToken = default);
    Task DeleteByDocumentIdAsync(Guid aiSearchId, Guid documentId, CancellationToken cancellationToken = default);
}
