using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.DataAccess.Entities.AIDocument;

namespace SharPaz.AI.DataAccess.Abstractions.Repositories.AIDocument;

public interface IAIDocumentApiRepository : IBaseRepository<AIDocumentApiEntity>
{
    Task<AIDocumentApiEntity?> GetActiveAsync(DatabaseConfiguration databaseConfiguration, CancellationToken cancellationToken = default);
}
