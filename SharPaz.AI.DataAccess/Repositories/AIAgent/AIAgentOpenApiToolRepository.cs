using SharPaz.AI.DataAccess.Abstractions.Repositories.AIAgent;
using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.DataAccess.Entities.AIAgent;
using Microsoft.Extensions.DependencyInjection;

namespace SharPaz.AI.DataAccess.Repositories.AIAgent;

public sealed class AIAgentOpenApiToolRepository(IServiceProvider serviceProvider) : IAIAgentOpenApiToolRepository
{
    public Task<AIAgentOpenApiToolEntity?> GetByIdAsync(
        DatabaseConfiguration databaseConfiguration,
        Guid id,
        CancellationToken cancellationToken = default) =>
        GetRepository(databaseConfiguration).GetByIdAsync(databaseConfiguration, id, cancellationToken);

    public Task<List<AIAgentOpenApiToolEntity>> GetAllAsync(
        DatabaseConfiguration databaseConfiguration,
        CancellationToken cancellationToken = default) =>
        GetRepository(databaseConfiguration).GetAllAsync(databaseConfiguration, cancellationToken);

    public Task<List<AIAgentOpenApiToolEntity>> GetByAgentNameAsync(
        DatabaseConfiguration databaseConfiguration,
        string agentName,
        CancellationToken cancellationToken = default) =>
        GetRepository(databaseConfiguration).GetByAgentNameAsync(databaseConfiguration, agentName, cancellationToken);

    public Task InsertOneAsync(
        DatabaseConfiguration databaseConfiguration,
        AIAgentOpenApiToolEntity entity,
        CancellationToken cancellationToken = default) =>
        GetRepository(databaseConfiguration).InsertOneAsync(databaseConfiguration, entity, cancellationToken);

    public Task UpdateOneAsync(
        DatabaseConfiguration databaseConfiguration,
        AIAgentOpenApiToolEntity entity,
        CancellationToken cancellationToken = default) =>
        GetRepository(databaseConfiguration).UpdateOneAsync(databaseConfiguration, entity, cancellationToken);

    public Task DeleteByIdAsync(
        DatabaseConfiguration databaseConfiguration,
        Guid id,
        CancellationToken cancellationToken = default) =>
        GetRepository(databaseConfiguration).DeleteByIdAsync(databaseConfiguration, id, cancellationToken);

    private IAIAgentOpenApiToolRepository GetRepository(DatabaseConfiguration databaseConfiguration) =>
        serviceProvider
            .GetKeyedServices<IAIAgentOpenApiToolRepository>(databaseConfiguration.ApiConfiguration.ApiType.ServiceKey)
            .SingleOrDefault()
        ?? throw new NotSupportedException(
            $"The AI agent OpenAPI tool repository for API type '{databaseConfiguration.ApiConfiguration.ApiType.ServiceKey}' is not supported.");
}
