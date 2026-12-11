using SharPaz.AI.DataAccess.Abstractions.Repositories.Conversation;
using SharPaz.AI.DataAccess.Abstractions.Services;
using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.DataAccess.Entities.Conversation;

namespace SharPaz.AI.DataAccess.Repositories.Conversation
{
    public class LDBConversationRepository : LocalLiteDBDataAccess<ConversationEntity>, IConversationRepository
    {
        public Task<List<ConversationEntity>> GetAllByAgentNameAsync(DatabaseConfiguration databaseConfiguration, string agentName, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentException.ThrowIfNullOrWhiteSpace(agentName);
            ArgumentNullException.ThrowIfNull(databaseConfiguration.TableName);

            using var db = this.OpenConnection();
            var collection = db.GetCollection<ConversationEntity>(databaseConfiguration.TableName);
            return Task.FromResult(collection.Find(x => x.AgentName == agentName).OrderByDescending(el => el.UpdatedAt).ToList());
        }
    }
}