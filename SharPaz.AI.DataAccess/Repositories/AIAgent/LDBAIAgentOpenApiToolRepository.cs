using SharPaz.AI.DataAccess.Abstractions.Repositories.AIAgent;
using SharPaz.AI.DataAccess.Abstractions.Services;
using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.DataAccess.Entities.AIAgent;

namespace SharPaz.AI.DataAccess.Repositories.AIAgent;

public sealed class LDBAIAgentOpenApiToolRepository : LocalLiteDBDataAccess<AIAgentOpenApiToolEntity>, IAIAgentOpenApiToolRepository
{
    public Task<List<AIAgentOpenApiToolEntity>> GetByAgentNameAsync(
        DatabaseConfiguration databaseConfiguration,
        string agentName,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentException.ThrowIfNullOrWhiteSpace(agentName);
        ArgumentNullException.ThrowIfNull(databaseConfiguration.TableName);

        using var db = OpenConnection();
        var collection = db.GetCollection<AIAgentOpenApiToolEntity>(databaseConfiguration.TableName);
        return Task.FromResult(
            collection.Find(entity => entity.AgentName == agentName)
                .OrderBy(entity => entity.Title)
                .ToList());
    }
}
