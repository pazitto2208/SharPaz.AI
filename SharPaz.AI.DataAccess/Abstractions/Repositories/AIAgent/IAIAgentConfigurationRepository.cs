using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.DataAccess.Entities.AIAgent;

namespace SharPaz.AI.DataAccess.Abstractions.Repositories.AIAgent
{
    public interface IAIAgentConfigurationRepository : IBaseRepository<AIAgentConfigurationEntity>
    {
        Task<List<AIAgentConfigurationEntity>> GetByAgentNameAsync(DatabaseConfiguration databaseConfiguration, string agentName, CancellationToken cancellationToken = default);
        Task<AIAgentConfigurationEntity?> GetActiveByAgentNameAsync(DatabaseConfiguration databaseConfiguration, string agentName, CancellationToken cancellationToken = default);
    }
}