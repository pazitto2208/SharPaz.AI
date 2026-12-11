using SharPaz.AI.Application.Abstractions.AIAgent;
using SharPaz.AI.Application.Dtos.AIAgent;
using SharPaz.AI.Application.Mappers.AIAgent;
using SharPaz.AI.Application.Configurations;
using SharPaz.AI.DataAccess.Abstractions.Repositories.AIAgent;
using SharPaz.AI.DataAccess.Configurations;
using Microsoft.Extensions.Options;

namespace SharPaz.AI.Application.Services.AIAgent
{
    public class AIAgentInstructionsService
    (
        IAIAgentInstructionsRepository aIAgentInstructionsRepository,
        IOptions<ApplicationConfiguration> applicationConfiguration
    ) : IAIAgentInstructionsService
    {
        private readonly DatabaseConfiguration _databaseConfiguration = applicationConfiguration.Value.DatabasesConfiguration.AIAgentInstructionsDatabaseConfiguration;

        public async Task<AIAgentInstructionsDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await aIAgentInstructionsRepository.GetByIdAsync(_databaseConfiguration, id, cancellationToken);
            return entity?.ToDto();
        }

        public async Task<List<AIAgentInstructionsDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var entities = await aIAgentInstructionsRepository.GetAllAsync(_databaseConfiguration, cancellationToken);
            return entities.Select(x => x.ToDto()).ToList();
        }

        public async Task InsertOneAsync(AIAgentInstructionsDto entity, CancellationToken cancellationToken = default)
        {
            var existingInstructions = await GetByIdAsync(entity.Id, cancellationToken);
            if (existingInstructions is not null) throw new InvalidOperationException($"An instruction record already exists with the specified ID: {entity.Id}");
            await aIAgentInstructionsRepository.InsertOneAsync(_databaseConfiguration, entity.ToEntity(), cancellationToken);
        }

        public async Task UpdateOneAsync(AIAgentInstructionsDto entity, CancellationToken cancellationToken = default)
        {
            _ = await GetByIdAsync(entity.Id, cancellationToken) ?? throw new KeyNotFoundException($"No instruction record exists with the specified ID: {entity.Id}");
            await aIAgentInstructionsRepository.UpdateOneAsync(_databaseConfiguration, entity.ToEntity(), cancellationToken);
        }

        public async Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var existingInstructions = await GetByIdAsync(id, cancellationToken) ?? throw new KeyNotFoundException($"No instruction record exists with the specified ID: {id}");
            await aIAgentInstructionsRepository.DeleteByIdAsync(_databaseConfiguration, existingInstructions.Id, cancellationToken);
        }

        public async Task<List<AIAgentInstructionsDto>> GetByAgentNameAsync(string agentName, CancellationToken cancellationToken = default)
        {
            var entities = await aIAgentInstructionsRepository.GetByAgentNameAsync(_databaseConfiguration, agentName, cancellationToken);
            return entities.Select(x => x.ToDto()).ToList();
        }

        public async Task<AIAgentInstructionsDto?> GetActiveByAgentNameAsync(string agentName, CancellationToken cancellationToken = default)
        {
            var entity = await aIAgentInstructionsRepository.GetActiveByAgentNameAsync(_databaseConfiguration, agentName, cancellationToken);
            return entity?.ToDto();
        }
    }
}