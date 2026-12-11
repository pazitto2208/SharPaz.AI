using SharPaz.AI.Application.Abstractions.AIAgent;
using SharPaz.AI.Application.Configurations;
using SharPaz.AI.Application.Dtos.AIAgent;
using SharPaz.AI.Application.Mappers.AIAgent;
using SharPaz.AI.DataAccess.Abstractions.Repositories.AIAgent;
using SharPaz.AI.DataAccess.Configurations;
using Microsoft.Extensions.Options;

namespace SharPaz.AI.Application.Services.AIAgent;

public sealed class AIAgentOpenApiToolService(
    IAIAgentOpenApiToolRepository repository,
    IOptions<ApplicationConfiguration> applicationConfiguration) : IAIAgentOpenApiToolService
{
    private readonly DatabaseConfiguration _databaseConfiguration =
        applicationConfiguration.Value.DatabasesConfiguration.AIAgentOpenApiToolDatabaseConfiguration;

    public async Task<List<AIAgentOpenApiToolDto>> GetByAgentNameAsync(
        string agentName,
        CancellationToken cancellationToken = default)
    {
        var entities = await repository.GetByAgentNameAsync(_databaseConfiguration, agentName, cancellationToken);
        return entities.Select(entity => entity.ToDto()).ToList();
    }

    public async Task<AIAgentOpenApiToolDto?> GetByIdAsync(
        string agentName,
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(_databaseConfiguration, id, cancellationToken);
        return entity is not null && entity.AgentName == agentName ? entity.ToDto() : null;
    }

    public async Task<AIAgentOpenApiToolDto> CreateAsync(
        string agentName,
        AIAgentOpenApiToolDto request,
        CancellationToken cancellationToken = default)
    {
        var entity = request.ToEntity();
        await repository.InsertOneAsync(_databaseConfiguration, entity, cancellationToken);
        return entity.ToDto();
    }

    public async Task<AIAgentOpenApiToolDto?> UpdateAsync(
        string agentName,
        Guid id,
        AIAgentOpenApiToolDto request,
        CancellationToken cancellationToken = default)
    {
        var existing = await repository.GetByIdAsync(_databaseConfiguration, id, cancellationToken);
        if (existing is null || existing.AgentName != agentName)
            return null;
        var updatedEntity = request.ToEntity();
        await repository.UpdateOneAsync(_databaseConfiguration, updatedEntity, cancellationToken);
        return updatedEntity.ToDto();
    }

    public async Task<bool> DeleteAsync(
        string agentName,
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var existing = await repository.GetByIdAsync(_databaseConfiguration, id, cancellationToken);
        if (existing is null || existing.AgentName != agentName)
            return false;

        await repository.DeleteByIdAsync(_databaseConfiguration, id, cancellationToken);
        return true;
    }

}
