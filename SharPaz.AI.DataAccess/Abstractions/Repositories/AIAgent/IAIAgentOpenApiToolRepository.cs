using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.DataAccess.Entities.AIAgent;

namespace SharPaz.AI.DataAccess.Abstractions.Repositories.AIAgent;

public interface IAIAgentOpenApiToolRepository : IBaseRepository<AIAgentOpenApiToolEntity>
{
    Task<List<AIAgentOpenApiToolEntity>> GetByAgentNameAsync(
        DatabaseConfiguration databaseConfiguration,
        string agentName,
        CancellationToken cancellationToken = default);
}
