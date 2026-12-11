using SharPaz.AI.Application.Abstractions.AIAgent;
using SharPaz.AI.Application.Dtos.AIAgent;
using SharPaz.AI.Application.Mappers.AIAgent;
using SharPaz.AI.Application.Configurations;
using SharPaz.AI.DataAccess.Abstractions.Repositories.AIAgent;
using SharPaz.AI.DataAccess.Configurations;
using Microsoft.Extensions.Options;

namespace SharPaz.AI.Application.Services.AIAgent
{
    public class AIAgentConfigurationService
    (
        IAIAgentConfigurationRepository aIAgentConfigurationRepository,
        IAIAgentApiRepository aIAgentApiRepository,
        IOptions<ApplicationConfiguration> applicationConfiguration
    ) : IAIAgentConfigurationService
    {
        private readonly DatabaseConfiguration _databaseConfiguration = applicationConfiguration.Value.DatabasesConfiguration.AIAgentConfigurationDatabaseConfiguration;
        private readonly DatabaseConfiguration _apiDatabaseConfiguration = applicationConfiguration.Value.DatabasesConfiguration.AIAgentApiDatabaseConfiguration;

        public async Task<AIAgentConfigurationDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await aIAgentConfigurationRepository.GetByIdAsync(_databaseConfiguration, id, cancellationToken);
            return entity?.ToDto();
        }

        public async Task<List<AIAgentConfigurationDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var entities = await aIAgentConfigurationRepository.GetAllAsync(_databaseConfiguration, cancellationToken);
            return entities.Select(entity => entity.ToDto()).ToList();
        }

        public async Task<AIAgentConfigurationDto?> GetActiveByAgentNameAsync(string agentName, CancellationToken cancellationToken = default)
        {
            var entity = await aIAgentConfigurationRepository.GetActiveByAgentNameAsync(_databaseConfiguration, agentName, cancellationToken);
            return entity?.ToDto();
        }

        public async Task<List<AIAgentConfigurationDto>> GetAllByAgentNameAsync(string agentName, CancellationToken cancellationToken = default)
        {
            var entities = await aIAgentConfigurationRepository.GetByAgentNameAsync(_databaseConfiguration, agentName, cancellationToken);
            return entities.Select(entity => entity.ToDto()).ToList();
        }

        public async Task InsertOneAsync(AIAgentConfigurationDto entity, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(entity.AgentName);
            var existingConfiguration = await GetByIdAsync(entity.Id, cancellationToken);
            if (existingConfiguration is not null) throw new InvalidOperationException($"An agent configuration record already exists with the specified ID: {entity.Id}");
            _ = await aIAgentApiRepository.GetByIdAsync(_apiDatabaseConfiguration, entity.AIAgentApiId, cancellationToken) ?? throw new KeyNotFoundException($"No API record exists with the specified ID: {entity.AIAgentApiId}");
            var configurations = await GetAllByAgentNameAsync(entity.AgentName, cancellationToken);
            if (configurations.Count == 0)
                entity.IsActive = true;
            await aIAgentConfigurationRepository.InsertOneAsync(_databaseConfiguration, entity.ToEntity(), cancellationToken);
        }

        public async Task UpdateOneAsync(AIAgentConfigurationDto entity, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(entity.AgentName);
            var existing = await GetByIdAsync(entity.Id, cancellationToken)
                ?? throw new KeyNotFoundException($"No agent configuration record exists with the specified ID: {entity.Id}");
            if (!string.Equals(existing.AgentName, entity.AgentName, StringComparison.Ordinal))
                throw new InvalidOperationException("The agent name associated with a configuration cannot be changed.");
            _ = await aIAgentApiRepository.GetByIdAsync(_apiDatabaseConfiguration, entity.AIAgentApiId, cancellationToken) ?? throw new KeyNotFoundException($"No API record exists with the specified ID: {entity.AIAgentApiId}");
            entity.CreatedAt = existing.CreatedAt;
            await aIAgentConfigurationRepository.UpdateOneAsync(_databaseConfiguration, entity.ToEntity(), cancellationToken);
        }

        public async Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            _ = await GetByIdAsync(id, cancellationToken) ?? throw new KeyNotFoundException($"No agent configuration record exists with the specified ID: {id}");
            await aIAgentConfigurationRepository.DeleteByIdAsync(_databaseConfiguration, id, cancellationToken);
        }
    }
}