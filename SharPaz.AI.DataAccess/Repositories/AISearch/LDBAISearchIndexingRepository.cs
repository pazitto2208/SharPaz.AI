using SharPaz.AI.DataAccess.Abstractions.Repositories.AISearch;
using SharPaz.AI.DataAccess.Abstractions.Services;
using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.DataAccess.Entities.AISearch;

namespace SharPaz.AI.DataAccess.Repositories.AISearch;

public sealed class LDBAISearchIndexingRepository
    : LocalLiteDBDataAccess<AISearchIndexingEntity>, IAISearchIndexingRepository
{
    public Task<List<AISearchIndexingEntity>> GetAllByDocumentIdAsync(
        DatabaseConfiguration config,
        Guid aiSearchId,
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(config.TableName);
        using var db = OpenConnection();
        return Task.FromResult(
            db.GetCollection<AISearchIndexingEntity>(config.TableName)
                .Find(entity => entity.AISearchId == aiSearchId && entity.DocumentId == documentId)
                .OrderByDescending(entity => entity.CreatedAt)
                .ToList());
    }

    public Task<List<AISearchIndexingEntity>> GetLatestByDocumentIdAsync(
        DatabaseConfiguration config,
        Guid aiSearchId,
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(config.TableName);
        using var db = OpenConnection();
        return Task.FromResult(
            db.GetCollection<AISearchIndexingEntity>(config.TableName)
                .Find(entity => entity.AISearchId == aiSearchId && entity.DocumentId == documentId)
                .OrderByDescending(entity => entity.CreatedAt)
                .Take(1)
                .ToList());
    }

    public Task<List<AISearchIndexingEntity>> GetAllLatestAsync(
        DatabaseConfiguration config,
        Guid aiSearchId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(config.TableName);
        using var db = OpenConnection();
        return Task.FromResult(
            db.GetCollection<AISearchIndexingEntity>(config.TableName)
                .Find(entity => entity.AISearchId == aiSearchId)
                .OrderByDescending(entity => entity.CreatedAt)
                .GroupBy(entity => entity.DocumentId)
                .Select(group => group.First())
                .ToList());
    }

    public Task DeleteByDocumentIdAsync(
        DatabaseConfiguration config,
        Guid aiSearchId,
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(config.TableName);
        using var db = OpenConnection();
        var collection = db.GetCollection<AISearchIndexingEntity>(config.TableName);
        var entities = collection
            .Find(entity => entity.AISearchId == aiSearchId && entity.DocumentId == documentId)
            .ToList();

        foreach (var entity in entities)
        {
            cancellationToken.ThrowIfCancellationRequested();
            collection.Delete(entity.Id);
        }

        return Task.CompletedTask;
    }
}
