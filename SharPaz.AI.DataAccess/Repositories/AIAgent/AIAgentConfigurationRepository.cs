using SharPaz.AI.DataAccess.Abstractions.Repositories.AIAgent;
using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.DataAccess.Entities.AIAgent;
using Microsoft.Extensions.DependencyInjection;

namespace SharPaz.AI.DataAccess.Repositories.AIAgent
{
    public class AIAgentConfigurationRepository : IAIAgentConfigurationRepository
    {
        private readonly IServiceProvider _serviceProvider;
        public AIAgentConfigurationRepository
        (
            IServiceProvider serviceProvider
        )
        {
            _serviceProvider = serviceProvider;
        }

        public Task<AIAgentConfigurationEntity?> GetByIdAsync(DatabaseConfiguration databaseConfiguration, Guid id, CancellationToken cancellationToken = default)
        {
            var repository = GetRepository(databaseConfiguration);
            return repository.GetByIdAsync(databaseConfiguration, id, cancellationToken);
        }

        public Task<List<AIAgentConfigurationEntity>> GetAllAsync(DatabaseConfiguration databaseConfiguration, CancellationToken cancellationToken = default)
        {
            var repository = GetRepository(databaseConfiguration);
            return repository.GetAllAsync(databaseConfiguration, cancellationToken);
        }

        public Task InsertOneAsync(DatabaseConfiguration databaseConfiguration, AIAgentConfigurationEntity entity, CancellationToken cancellationToken = default)
        {
            var repository = GetRepository(databaseConfiguration);
            return repository.InsertOneAsync(databaseConfiguration, entity, cancellationToken);
        }

        public Task UpdateOneAsync(DatabaseConfiguration databaseConfiguration, AIAgentConfigurationEntity entity, CancellationToken cancellationToken = default)
        {
            var repository = GetRepository(databaseConfiguration);
            return repository.UpdateOneAsync(databaseConfiguration, entity, cancellationToken);
        }

        public Task DeleteByIdAsync(DatabaseConfiguration databaseConfiguration, Guid id, CancellationToken cancellationToken = default)
        {
            var repository = GetRepository(databaseConfiguration);
            return repository.DeleteByIdAsync(databaseConfiguration, id, cancellationToken);
        }

        public Task<List<AIAgentConfigurationEntity>> GetByAgentNameAsync(DatabaseConfiguration databaseConfiguration, string agentName, CancellationToken cancellationToken = default)
        {
            var repository = GetRepository(databaseConfiguration);
            return repository.GetByAgentNameAsync(databaseConfiguration, agentName, cancellationToken);
        }

        public Task<AIAgentConfigurationEntity?> GetActiveByAgentNameAsync(DatabaseConfiguration databaseConfiguration, string agentName, CancellationToken cancellationToken = default)
        {
            var repository = GetRepository(databaseConfiguration);
            return repository.GetActiveByAgentNameAsync(databaseConfiguration, agentName, cancellationToken);
        }

        private IAIAgentConfigurationRepository GetRepository(DatabaseConfiguration databaseConfiguration)
        {
            var repository = _serviceProvider
                .GetKeyedServices<IAIAgentConfigurationRepository>(databaseConfiguration.ApiConfiguration.ApiType.ServiceKey)
                .SingleOrDefault()
                ?? throw new NotSupportedException($"The AI agent configuration repository for API type '{databaseConfiguration.ApiConfiguration.ApiType.ServiceKey}' is not supported.");
            return repository;
        }
    }
}