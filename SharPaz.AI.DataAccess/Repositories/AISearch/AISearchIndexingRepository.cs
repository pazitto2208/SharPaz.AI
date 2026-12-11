using SharPaz.AI.DataAccess.Abstractions.Repositories.AISearch;
using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.DataAccess.Entities.AISearch;
using Microsoft.Extensions.DependencyInjection;

namespace SharPaz.AI.DataAccess.Repositories.AISearch;

public sealed class AISearchIndexingRepository(
    IServiceProvider serviceProvider)
    : IAISearchIndexingRepository
{
    public Task<AISearchIndexingEntity?> GetByIdAsync(DatabaseConfiguration config, Guid id, CancellationToken cancellationToken = default) =>
        GetRepository(config).GetByIdAsync(config, id, cancellationToken);

    public Task<List<AISearchIndexingEntity>> GetAllAsync(DatabaseConfiguration config, CancellationToken cancellationToken = default) =>
        GetRepository(config).GetAllAsync(config, cancellationToken);

    public Task<List<AISearchIndexingEntity>> GetAllByDocumentIdAsync(
        DatabaseConfiguration config,
        Guid aiSearchId,
        Guid documentId,
        CancellationToken cancellationToken = default) =>
        GetRepository(config).GetAllByDocumentIdAsync(config, aiSearchId, documentId, cancellationToken);

    public Task<List<AISearchIndexingEntity>> GetLatestByDocumentIdAsync(
        DatabaseConfiguration config,
        Guid aiSearchId,
        Guid documentId,
        CancellationToken cancellationToken = default) =>
        GetRepository(config).GetLatestByDocumentIdAsync(config, aiSearchId, documentId, cancellationToken);

    public Task<List<AISearchIndexingEntity>> GetAllLatestAsync(
        DatabaseConfiguration config,
        Guid aiSearchId,
        CancellationToken cancellationToken = default) =>
        GetRepository(config).GetAllLatestAsync(config, aiSearchId, cancellationToken);

    public Task InsertOneAsync(DatabaseConfiguration config, AISearchIndexingEntity entity, CancellationToken cancellationToken = default) =>
        GetRepository(config).InsertOneAsync(config, entity, cancellationToken);

    public Task UpdateOneAsync(DatabaseConfiguration config, AISearchIndexingEntity entity, CancellationToken cancellationToken = default) =>
        GetRepository(config).UpdateOneAsync(config, entity, cancellationToken);

    public Task DeleteByIdAsync(DatabaseConfiguration config, Guid id, CancellationToken cancellationToken = default) =>
        GetRepository(config).DeleteByIdAsync(config, id, cancellationToken);

    public Task DeleteByDocumentIdAsync(
        DatabaseConfiguration config,
        Guid aiSearchId,
        Guid documentId,
        CancellationToken cancellationToken = default) =>
        GetRepository(config).DeleteByDocumentIdAsync(config, aiSearchId, documentId, cancellationToken);

    private IAISearchIndexingRepository GetRepository(DatabaseConfiguration config)
    {
        var repository = serviceProvider
            .GetKeyedServices<IAISearchIndexingRepository>(config.ApiConfiguration.ApiType.ServiceKey)
            .SingleOrDefault()
            ?? throw new NotSupportedException($"The AI search indexing repository for database type '{config.ApiConfiguration.ApiType.ServiceKey}' is not supported.");
        return repository;
    }
}
