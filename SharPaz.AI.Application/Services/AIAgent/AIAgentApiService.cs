using SharPaz.AI.Application.Abstractions.AIAgent;
using SharPaz.AI.Application.Dtos.AIAgent;
using SharPaz.AI.Application.Mappers.AIAgent;
using SharPaz.AI.Application.Configurations;
using SharPaz.AI.DataAccess.Abstractions.Repositories.AIAgent;
using SharPaz.AI.DataAccess.Configurations;
using Microsoft.Extensions.Options;

namespace SharPaz.AI.Application.Services.AIAgent
{
    public class AIAgentApiService
    (
        IAIAgentApiRepository aIAgentApiRepository,
        IOptions<ApplicationConfiguration> applicationConfiguration
    ) : IAIAgentApiService
    {
        private readonly DatabaseConfiguration _databaseConfiguration = applicationConfiguration.Value.DatabasesConfiguration.AIAgentApiDatabaseConfiguration;

        public async Task<AIAgentApiDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await aIAgentApiRepository.GetByIdAsync(_databaseConfiguration, id, cancellationToken);
            return entity?.ToDto();
        }

        public async Task<List<AIAgentApiDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var entities = await aIAgentApiRepository.GetAllAsync(_databaseConfiguration, cancellationToken);
            return entities.Select(entity => entity.ToDto()).ToList();
        }

        public async Task InsertOneAsync(AIAgentApiDto entity, CancellationToken cancellationToken = default)
        {
            Validate(entity);
            var existingApi = await GetByIdAsync(entity.Id, cancellationToken);
            if (existingApi is not null) throw new InvalidOperationException($"An API record already exists with the specified ID: {entity.Id}");
            await aIAgentApiRepository.InsertOneAsync(_databaseConfiguration, entity.ToEntity(), cancellationToken);
        }

        public async Task UpdateOneAsync(AIAgentApiDto entity, CancellationToken cancellationToken = default)
        {
            Validate(entity);
            _ = await GetByIdAsync(entity.Id, cancellationToken) ?? throw new KeyNotFoundException($"No API record exists with the specified ID: {entity.Id}");
            await aIAgentApiRepository.UpdateOneAsync(_databaseConfiguration, entity.ToEntity(), cancellationToken);
        }

        public async Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var existingApi = await GetByIdAsync(id, cancellationToken) ?? throw new KeyNotFoundException($"No API record exists with the specified ID: {id}");
            await aIAgentApiRepository.DeleteByIdAsync(_databaseConfiguration, existingApi.Id, cancellationToken);
        }

        private static void Validate(AIAgentApiDto entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            ArgumentException.ThrowIfNullOrWhiteSpace(entity.Name);
            ArgumentException.ThrowIfNullOrWhiteSpace(entity.ApiType);
            if (entity.Endpoint is not null && !Uri.TryCreate(entity.Endpoint, UriKind.Absolute, out _))
                throw new ArgumentException("The API endpoint must be an absolute URI.", nameof(entity.Endpoint));
        }
    }
}