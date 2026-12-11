using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.DataAccess.Entities.Conversation;

namespace SharPaz.AI.DataAccess.Abstractions.Repositories.Conversation
{
    public interface IConversationRepository : IBaseRepository<ConversationEntity>
    {
        Task<List<ConversationEntity>> GetAllByAgentNameAsync(DatabaseConfiguration databaseConfiguration, string agentName, CancellationToken cancellationToken = default);
    }
}
