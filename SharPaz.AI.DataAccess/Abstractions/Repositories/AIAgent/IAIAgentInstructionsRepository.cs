using SharPaz.AI.DataAccess.Entities.AIAgent;
using SharPaz.AI.DataAccess.Configurations;

namespace SharPaz.AI.DataAccess.Abstractions.Repositories.AIAgent
{
    public interface IAIAgentInstructionsRepository : IBaseRepository<AIAgentInstructionsEntity>
    {
        Task<List<AIAgentInstructionsEntity>> GetByAgentNameAsync(DatabaseConfiguration databaseConfiguration, string agentName, CancellationToken cancellationToken = default);
        Task<AIAgentInstructionsEntity?> GetActiveByAgentNameAsync(DatabaseConfiguration databaseConfiguration, string agentName, CancellationToken cancellationToken = default);
    }
}