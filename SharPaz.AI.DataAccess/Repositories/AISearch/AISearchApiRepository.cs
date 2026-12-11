using SharPaz.AI.DataAccess.Abstractions.Repositories.AISearch;
using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.DataAccess.Entities.AISearch;
using Microsoft.Extensions.DependencyInjection;

namespace SharPaz.AI.DataAccess.Repositories.AISearch;

public sealed class AISearchApiRepository(
    IServiceProvider serviceProvider)
    : IAISearchApiRepository
{
    public Task<AISearchApiEntity?> GetByIdAsync(DatabaseConfiguration config, Guid id, CancellationToken cancellationToken = default) =>
        GetRepository(config).GetByIdAsync(config, id, cancellationToken);

    public Task<List<AISearchApiEntity>> GetAllAsync(DatabaseConfiguration config, CancellationToken cancellationToken = default) =>
        GetRepository(config).GetAllAsync(config, cancellationToken);

    public Task InsertOneAsync(DatabaseConfiguration config, AISearchApiEntity entity, CancellationToken cancellationToken = default) =>
        GetRepository(config).InsertOneAsync(config, entity, cancellationToken);

    public Task UpdateOneAsync(DatabaseConfiguration config, AISearchApiEntity entity, CancellationToken cancellationToken = default) =>
        GetRepository(config).UpdateOneAsync(config, entity, cancellationToken);

    public Task DeleteByIdAsync(DatabaseConfiguration config, Guid id, CancellationToken cancellationToken = default) =>
        GetRepository(config).DeleteByIdAsync(config, id, cancellationToken);

    private IAISearchApiRepository GetRepository(DatabaseConfiguration config)
    {
        var repository = serviceProvider
            .GetKeyedServices<IAISearchApiRepository>(config.ApiConfiguration.ApiType.ServiceKey)
            .SingleOrDefault()
            ?? throw new NotSupportedException($"The AI search API repository for database type '{config.ApiConfiguration.ApiType.ServiceKey}' is not supported.");
        return repository;
    }
}
