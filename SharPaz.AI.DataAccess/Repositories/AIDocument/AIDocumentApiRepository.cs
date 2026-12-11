using SharPaz.AI.DataAccess.Abstractions.Repositories.AIDocument;
using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.DataAccess.Entities.AIDocument;
using Microsoft.Extensions.DependencyInjection;

namespace SharPaz.AI.DataAccess.Repositories.AIDocument;

public sealed class AIDocumentApiRepository(IServiceProvider serviceProvider) : IAIDocumentApiRepository
{
    public Task<AIDocumentApiEntity?> GetActiveAsync(DatabaseConfiguration config, CancellationToken cancellationToken = default) =>
        GetRepository(config).GetActiveAsync(config, cancellationToken);

    public Task<AIDocumentApiEntity?> GetByIdAsync(DatabaseConfiguration config, Guid id, CancellationToken cancellationToken = default) =>
        GetRepository(config).GetByIdAsync(config, id, cancellationToken);

    public Task<List<AIDocumentApiEntity>> GetAllAsync(DatabaseConfiguration config, CancellationToken cancellationToken = default) =>
        GetRepository(config).GetAllAsync(config, cancellationToken);

    public Task InsertOneAsync(DatabaseConfiguration config, AIDocumentApiEntity entity, CancellationToken cancellationToken = default) =>
        GetRepository(config).InsertOneAsync(config, entity, cancellationToken);

    public Task UpdateOneAsync(DatabaseConfiguration config, AIDocumentApiEntity entity, CancellationToken cancellationToken = default) =>
        GetRepository(config).UpdateOneAsync(config, entity, cancellationToken);

    public Task DeleteByIdAsync(DatabaseConfiguration config, Guid id, CancellationToken cancellationToken = default) =>
        GetRepository(config).DeleteByIdAsync(config, id, cancellationToken);

    private IAIDocumentApiRepository GetRepository(DatabaseConfiguration config)
    {
        var repository = serviceProvider
            .GetKeyedServices<IAIDocumentApiRepository>(config.ApiConfiguration.ApiType.ServiceKey)
            .SingleOrDefault()
            ?? throw new NotSupportedException($"The AI document API repository for database type '{config.ApiConfiguration.ApiType.ServiceKey}' is not supported.");
        return repository;
    }
}
