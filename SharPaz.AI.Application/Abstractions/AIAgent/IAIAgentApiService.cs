using SharPaz.AI.Application.Dtos.AIAgent;

namespace SharPaz.AI.Application.Abstractions.AIAgent
{
    public interface IAIAgentApiService
    {
        Task<AIAgentApiDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<List<AIAgentApiDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task InsertOneAsync(AIAgentApiDto entity, CancellationToken cancellationToken = default);
        Task UpdateOneAsync(AIAgentApiDto entity, CancellationToken cancellationToken = default);
        Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}