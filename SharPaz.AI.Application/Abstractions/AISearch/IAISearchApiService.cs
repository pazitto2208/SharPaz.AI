using SharPaz.AI.Application.Dtos.AISearch;

namespace SharPaz.AI.Application.Abstractions.AISearch;

public interface IAISearchApiService
{
    Task<AISearchApiDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<AISearchApiDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task InsertOneAsync(AISearchApiDto entity, CancellationToken cancellationToken = default);
    Task UpdateOneAsync(AISearchApiDto entity, CancellationToken cancellationToken = default);
    Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
