using SharPaz.AI.Application.Dtos.AIAgent;

namespace SharPaz.AI.Application.Abstractions.AIAgent;

public interface IAIAgentOpenApiToolService
{
    Task<List<AIAgentOpenApiToolDto>> GetByAgentNameAsync(
        string agentName,
        CancellationToken cancellationToken = default);

    Task<AIAgentOpenApiToolDto?> GetByIdAsync(
        string agentName,
        Guid id,
        CancellationToken cancellationToken = default);

    Task<AIAgentOpenApiToolDto> CreateAsync(
        string agentName,
        AIAgentOpenApiToolDto request,
        CancellationToken cancellationToken = default);

    Task<AIAgentOpenApiToolDto?> UpdateAsync(
        string agentName,
        Guid id,
        AIAgentOpenApiToolDto request,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        string agentName,
        Guid id,
        CancellationToken cancellationToken = default);

}
