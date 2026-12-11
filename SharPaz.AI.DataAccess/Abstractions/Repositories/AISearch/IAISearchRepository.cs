using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.DataAccess.Entities.AISearch;

namespace SharPaz.AI.DataAccess.Abstractions.Repositories.AISearch;

public interface IAISearchRepository : IBaseRepository<AISearchEntity>
{
    Task<List<AISearchEntity>> GetByApiIdAsync(DatabaseConfiguration databaseConfiguration, Guid apiId, CancellationToken cancellationToken = default);
}
