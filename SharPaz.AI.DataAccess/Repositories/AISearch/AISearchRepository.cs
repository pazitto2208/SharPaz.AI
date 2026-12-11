using SharPaz.AI.DataAccess.Abstractions.Repositories.AISearch;
using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.DataAccess.Entities.AISearch;
using Microsoft.Extensions.DependencyInjection;

namespace SharPaz.AI.DataAccess.Repositories.AISearch;

public sealed class AISearchRepository(
    IServiceProvider serviceProvider
    )
    : IAISearchRepository
{
    public Task<AISearchEntity?> GetByIdAsync(DatabaseConfiguration config, Guid id, CancellationToken cancellationToken = default) =>
        GetRepository(config).GetByIdAsync(config, id, cancellationToken);

    public Task<List<AISearchEntity>> GetAllAsync(DatabaseConfiguration config, CancellationToken cancellationToken = default) =>
        GetRepository(config).GetAllAsync(config, cancellationToken);

    public Task<List<AISearchEntity>> GetByApiIdAsync(DatabaseConfiguration config, Guid apiId, CancellationToken cancellationToken = default) =>
        GetRepository(config).GetByApiIdAsync(config, apiId, cancellationToken);

    public Task InsertOneAsync(DatabaseConfiguration config, AISearchEntity entity, CancellationToken cancellationToken = default) =>
        GetRepository(config).InsertOneAsync(config, entity, cancellationToken);

    public Task UpdateOneAsync(DatabaseConfiguration config, AISearchEntity entity, CancellationToken cancellationToken = default) =>
        GetRepository(config).UpdateOneAsync(config, entity, cancellationToken);

    public Task DeleteByIdAsync(DatabaseConfiguration config, Guid id, CancellationToken cancellationToken = default) =>
        GetRepository(config).DeleteByIdAsync(config, id, cancellationToken);

    private IAISearchRepository GetRepository(DatabaseConfiguration config)
    {
        var repository = serviceProvider
            .GetKeyedServices<IAISearchRepository>(config.ApiConfiguration.ApiType.ServiceKey)
            .SingleOrDefault()
            ?? throw new NotSupportedException($"The AI search repository for database type '{config.ApiConfiguration.ApiType.ServiceKey}' is not supported.");
        return repository;
    }
}
