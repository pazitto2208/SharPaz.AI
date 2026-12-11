using SharPaz.AI.DataAccess.Abstractions.Repositories.Conversation;
using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.DataAccess.Entities.Conversation;
using Microsoft.Extensions.DependencyInjection;

namespace SharPaz.AI.DataAccess.Repositories.Conversation
{
    public class ConversationRepository : IConversationRepository
    {
        private readonly IServiceProvider _serviceProvider;

        public ConversationRepository
        (
            IServiceProvider serviceProvider
        )
        {
            _serviceProvider = serviceProvider;
        }

        public Task<ConversationEntity?> GetByIdAsync(DatabaseConfiguration databaseConfiguration, Guid id, CancellationToken cancellationToken = default)
        {
            var repository = GetRepository(databaseConfiguration);
            return repository.GetByIdAsync(databaseConfiguration, id, cancellationToken);
        }

        public Task<List<ConversationEntity>> GetAllAsync(DatabaseConfiguration databaseConfiguration, CancellationToken cancellationToken = default)
        {
            var repository = GetRepository(databaseConfiguration);
            return repository.GetAllAsync(databaseConfiguration, cancellationToken);
        }

        public Task InsertOneAsync(DatabaseConfiguration databaseConfiguration, ConversationEntity entity, CancellationToken cancellationToken = default)
        {
            var repository = GetRepository(databaseConfiguration);
            return repository.InsertOneAsync(databaseConfiguration, entity, cancellationToken);
        }

        public Task UpdateOneAsync(DatabaseConfiguration databaseConfiguration, ConversationEntity entity, CancellationToken cancellationToken = default)
        {
            var repository = GetRepository(databaseConfiguration);
            return repository.UpdateOneAsync(databaseConfiguration, entity, cancellationToken);
        }

        public Task DeleteByIdAsync(DatabaseConfiguration databaseConfiguration, Guid id, CancellationToken cancellationToken = default)
        {
            var repository = GetRepository(databaseConfiguration);
            return repository.DeleteByIdAsync(databaseConfiguration, id, cancellationToken);
        }

        public Task<List<ConversationEntity>> GetAllByAgentNameAsync(DatabaseConfiguration databaseConfiguration, string agentName, CancellationToken cancellationToken = default)
        {
            var repository = GetRepository(databaseConfiguration);
            return repository.GetAllByAgentNameAsync(databaseConfiguration, agentName, cancellationToken);
        }

        private IConversationRepository GetRepository(DatabaseConfiguration databaseConfiguration)
        {
            var repository = _serviceProvider
                .GetKeyedServices<IConversationRepository>(databaseConfiguration.ApiConfiguration.ApiType.ServiceKey)
                .SingleOrDefault()
                ?? throw new NotSupportedException($"The conversation repository for API type '{databaseConfiguration.ApiConfiguration.ApiType.ServiceKey}' is not supported.");
            return repository;
        }
    }
}
