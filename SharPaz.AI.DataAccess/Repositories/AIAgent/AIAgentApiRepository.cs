using SharPaz.AI.DataAccess.Abstractions.Repositories.AIAgent;
using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.DataAccess.Entities.AIAgent;
using Microsoft.Extensions.DependencyInjection;

namespace SharPaz.AI.DataAccess.Repositories.AIAgent
{
    public class AIAgentApiRepository : IAIAgentApiRepository
    {
        private readonly IServiceProvider _serviceProvider;

        public AIAgentApiRepository
        (
            IServiceProvider serviceProvider
        )
        {
            _serviceProvider = serviceProvider;
        }

        public Task<AIAgentApiEntity?> GetByIdAsync(DatabaseConfiguration databaseConfiguration, Guid id, CancellationToken cancellationToken = default)
        {
            var repository = GetRepository(databaseConfiguration);
            return repository.GetByIdAsync(databaseConfiguration, id, cancellationToken);
        }

        public Task<List<AIAgentApiEntity>> GetAllAsync(DatabaseConfiguration databaseConfiguration, CancellationToken cancellationToken = default)
        {
            var repository = GetRepository(databaseConfiguration);
            return repository.GetAllAsync(databaseConfiguration, cancellationToken);
        }

        public Task InsertOneAsync(DatabaseConfiguration databaseConfiguration, AIAgentApiEntity entity, CancellationToken cancellationToken = default)
        {
            var repository = GetRepository(databaseConfiguration);
            return repository.InsertOneAsync(databaseConfiguration, entity, cancellationToken);
        }

        public Task UpdateOneAsync(DatabaseConfiguration databaseConfiguration, AIAgentApiEntity entity, CancellationToken cancellationToken = default)
        {
            var repository = GetRepository(databaseConfiguration);
            return repository.UpdateOneAsync(databaseConfiguration, entity, cancellationToken);
        }

        public Task DeleteByIdAsync(DatabaseConfiguration databaseConfiguration, Guid id, CancellationToken cancellationToken = default)
        {
            var repository = GetRepository(databaseConfiguration);
            return repository.DeleteByIdAsync(databaseConfiguration, id, cancellationToken);
        }

        private IAIAgentApiRepository GetRepository(DatabaseConfiguration databaseConfiguration)
        {
            var repository = _serviceProvider
                .GetKeyedServices<IAIAgentApiRepository>(databaseConfiguration.ApiConfiguration.ApiType.ServiceKey)
                .SingleOrDefault()
                ?? throw new NotSupportedException($"The AI agent API repository for API type '{databaseConfiguration.ApiConfiguration.ApiType.ServiceKey}' is not supported.");
            return repository;
        }
    }
}