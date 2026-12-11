using SharPaz.AI.Application.Dtos.AIAgent;

namespace SharPaz.AI.Application.Abstractions.AIAgent
{
    public interface IAIAgentConfigurationService
    {
        Task<AIAgentConfigurationDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<List<AIAgentConfigurationDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<AIAgentConfigurationDto?> GetActiveByAgentNameAsync(string agentName, CancellationToken cancellationToken = default);
        Task<List<AIAgentConfigurationDto>> GetAllByAgentNameAsync(string agentName, CancellationToken cancellationToken = default);
        Task InsertOneAsync(AIAgentConfigurationDto entity, CancellationToken cancellationToken = default);
        Task UpdateOneAsync(AIAgentConfigurationDto entity, CancellationToken cancellationToken = default);
        Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}