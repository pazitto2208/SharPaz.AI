using SharPaz.AI.DataAccess.Abstractions.Repositories.AISearch;
using SharPaz.AI.DataAccess.Abstractions.Services;
using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.DataAccess.Entities.AISearch;

namespace SharPaz.AI.DataAccess.Repositories.AISearch;

public sealed class LDBAISearchRepository : LocalLiteDBDataAccess<AISearchEntity>, IAISearchRepository
{

    public Task<List<AISearchEntity>> GetByApiIdAsync(DatabaseConfiguration config, Guid apiId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(config.TableName);
        using var db = OpenConnection();
        return Task.FromResult(db.GetCollection<AISearchEntity>(config.TableName).Find(x => x.AISearchApiId == apiId).ToList());
    }

    public override Task InsertOneAsync(DatabaseConfiguration config, AISearchEntity entity, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentException.ThrowIfNullOrWhiteSpace(entity.Name);
        ArgumentNullException.ThrowIfNull(config.TableName);
        using var db = OpenConnection();
        var collection = db.GetCollection<AISearchEntity>(config.TableName);
        collection.EnsureIndex(x => x.Id, unique: true);
        collection.EnsureIndex(x => x.Name, unique: true);
        collection.Insert(entity);
        return Task.CompletedTask;
    }

    public override Task UpdateOneAsync(DatabaseConfiguration config, AISearchEntity entity, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentException.ThrowIfNullOrWhiteSpace(entity.Name);
        ArgumentNullException.ThrowIfNull(config.TableName);
        using var db = OpenConnection();
        var collection = db.GetCollection<AISearchEntity>(config.TableName);
        collection.EnsureIndex(x => x.Id, unique: true);
        collection.EnsureIndex(x => x.Name, unique: true);
        if (!collection.Update(entity)) throw new KeyNotFoundException($"No AI search index exists with the specified ID: {entity.Id}");
        return Task.CompletedTask;
    }
}
