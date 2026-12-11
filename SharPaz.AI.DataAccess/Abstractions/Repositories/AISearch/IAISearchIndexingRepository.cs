using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.DataAccess.Entities.AISearch;

namespace SharPaz.AI.DataAccess.Abstractions.Repositories.AISearch;

public interface IAISearchIndexingRepository : IBaseRepository<AISearchIndexingEntity>
{
    Task<List<AISearchIndexingEntity>> GetAllByDocumentIdAsync(DatabaseConfiguration databaseConfiguration, Guid aiSearchId, Guid documentId, CancellationToken cancellationToken = default);
    Task<List<AISearchIndexingEntity>> GetLatestByDocumentIdAsync(DatabaseConfiguration databaseConfiguration, Guid aiSearchId, Guid documentId, CancellationToken cancellationToken = default);
    Task<List<AISearchIndexingEntity>> GetAllLatestAsync(DatabaseConfiguration databaseConfiguration, Guid aiSearchId, CancellationToken cancellationToken = default);
    Task DeleteByDocumentIdAsync(DatabaseConfiguration databaseConfiguration, Guid aiSearchId, Guid documentId, CancellationToken cancellationToken = default);
}
