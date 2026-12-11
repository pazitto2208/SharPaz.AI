using SharPaz.AI.Application.Dtos.AIAgent;

namespace SharPaz.AI.Application.Abstractions.AIAgent
{
    public interface IAIAgentInstructionsService
    {
        Task<AIAgentInstructionsDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<List<AIAgentInstructionsDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task InsertOneAsync(AIAgentInstructionsDto entity, CancellationToken cancellationToken = default);
        Task UpdateOneAsync(AIAgentInstructionsDto entity, CancellationToken cancellationToken = default);
        Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<List<AIAgentInstructionsDto>> GetByAgentNameAsync(string agentName, CancellationToken cancellationToken = default);
        Task<AIAgentInstructionsDto?> GetActiveByAgentNameAsync(string agentName, CancellationToken cancellationToken = default);
    }
}