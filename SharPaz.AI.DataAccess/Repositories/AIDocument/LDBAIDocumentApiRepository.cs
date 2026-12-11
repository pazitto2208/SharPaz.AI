using SharPaz.AI.DataAccess.Abstractions.Repositories.AIDocument;
using SharPaz.AI.DataAccess.Abstractions.Services;
using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.DataAccess.Entities.AIDocument;

namespace SharPaz.AI.DataAccess.Repositories.AIDocument;

public sealed class LDBAIDocumentApiRepository : LocalLiteDBDataAccess<AIDocumentApiEntity>, IAIDocumentApiRepository
{
    public Task<AIDocumentApiEntity?> GetActiveAsync(DatabaseConfiguration config, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(config.TableName);
        using var db = OpenConnection();
        var entity = db.GetCollection<AIDocumentApiEntity>(config.TableName).FindOne(api => api.IsActive);
        return Task.FromResult<AIDocumentApiEntity?>(entity);
    }

    public override Task InsertOneAsync(DatabaseConfiguration config, AIDocumentApiEntity entity, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(config.TableName);
        ArgumentException.ThrowIfNullOrWhiteSpace(entity.Name);

        using var db = OpenConnection();
        ExecuteTransaction(db, () =>
        {
            var collection = db.GetCollection<AIDocumentApiEntity>(config.TableName);
            collection.EnsureIndex(api => api.Id, unique: true);

            collection.Insert(entity);
            EnsureActive(collection, entity, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
        });

        return Task.CompletedTask;
    }

    public override Task UpdateOneAsync(DatabaseConfiguration config, AIDocumentApiEntity entity, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(config.TableName);
        ArgumentException.ThrowIfNullOrWhiteSpace(entity.Name);

        using var db = OpenConnection();
        ExecuteTransaction(db, () =>
        {
            var collection = db.GetCollection<AIDocumentApiEntity>(config.TableName);
            var existing = collection.FindById(entity.Id)
                ?? throw new KeyNotFoundException($"No AI document API record exists with the specified ID: {entity.Id}");

            if (!collection.Update(entity))
                throw new KeyNotFoundException($"No AI document API record exists with the specified ID: {entity.Id}");
            EnsureActive(collection, entity, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
        });

        return Task.CompletedTask;
    }

    private static void EnsureActive(
        LiteDB.ILiteCollection<AIDocumentApiEntity> collection,
        AIDocumentApiEntity entity,
        CancellationToken cancellationToken = default)
    {
        if (!entity.IsActive) return;

        var activeApis = collection.Find(api => api.IsActive && api.Id != entity.Id).ToList();
        foreach (var api in activeApis)
        {
            cancellationToken.ThrowIfCancellationRequested();
            api.IsActive = false;
            collection.Update(api);
        }
    }
}
