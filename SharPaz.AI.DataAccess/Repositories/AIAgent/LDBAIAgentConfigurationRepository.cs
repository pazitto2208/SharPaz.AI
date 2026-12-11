using SharPaz.AI.DataAccess.Abstractions.Repositories.AIAgent;
using SharPaz.AI.DataAccess.Abstractions.Services;
using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.DataAccess.Entities.AIAgent;
namespace SharPaz.AI.DataAccess.Repositories.AIAgent
{
    public class LDBAIAgentConfigurationRepository : LocalLiteDBDataAccess<AIAgentConfigurationEntity>, IAIAgentConfigurationRepository
    {
        public Task<List<AIAgentConfigurationEntity>> GetByAgentNameAsync(DatabaseConfiguration databaseConfiguration, string agentName, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentException.ThrowIfNullOrWhiteSpace(agentName);
            ArgumentNullException.ThrowIfNull(databaseConfiguration.TableName);
            using var db = OpenConnection();
            var collection = db.GetCollection<AIAgentConfigurationEntity>(databaseConfiguration.TableName);
            return Task.FromResult(collection.Find(candidate => candidate.AgentName == agentName).OrderByDescending(candidate => candidate.CreatedAt).ToList());
        }

        public Task<AIAgentConfigurationEntity?> GetActiveByAgentNameAsync(DatabaseConfiguration databaseConfiguration, string agentName, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentException.ThrowIfNullOrWhiteSpace(agentName);
            ArgumentNullException.ThrowIfNull(databaseConfiguration.TableName);
            using var db = OpenConnection();
            var collection = db.GetCollection<AIAgentConfigurationEntity>(databaseConfiguration.TableName);
            var entity = collection.FindOne(candidate => candidate.AgentName == agentName && candidate.IsActive);
            return Task.FromResult<AIAgentConfigurationEntity?>(entity);
        }

        public override Task InsertOneAsync(DatabaseConfiguration databaseConfiguration, AIAgentConfigurationEntity entity, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(databaseConfiguration.TableName);
            using var db = OpenConnection();
            var collection = db.GetCollection<AIAgentConfigurationEntity>(databaseConfiguration.TableName);
            ExecuteTransaction(db, () =>
            {
                collection.EnsureIndex(candidate => candidate.Id, unique: true);
                collection.Insert(entity);
                EnsureActive(collection, entity, cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
            });
            return Task.CompletedTask;
        }

        public override Task UpdateOneAsync(DatabaseConfiguration databaseConfiguration, AIAgentConfigurationEntity entity, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(databaseConfiguration.TableName);
            using var db = OpenConnection();
            var collection = db.GetCollection<AIAgentConfigurationEntity>(databaseConfiguration.TableName);
            ExecuteTransaction(db, () =>
            {
                collection.EnsureIndex(candidate => candidate.Id, unique: true);
                if (!collection.Update(entity)) return;
                EnsureActive(collection, entity, cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
            });
            return Task.CompletedTask;
        }

        private static void EnsureActive(LiteDB.ILiteCollection<AIAgentConfigurationEntity> collection, AIAgentConfigurationEntity entity, CancellationToken cancellationToken = default)
        {
            if (entity.IsActive)
            {
                var activeInstructions = collection.Find(candidate => candidate.AgentName == entity.AgentName && candidate.IsActive && candidate.Id != entity.Id).ToList();
                foreach (var instructions in activeInstructions)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    instructions.IsActive = false;
                    collection.Update(instructions);
                }
            }
        }
    }
}