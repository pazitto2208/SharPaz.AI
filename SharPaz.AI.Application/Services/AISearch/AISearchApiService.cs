using SharPaz.AI.Application.Abstractions.AISearch;
using SharPaz.AI.Application.Configurations;
using SharPaz.AI.Application.Dtos.AISearch;
using SharPaz.AI.Application.Mappers.AISearch;
using SharPaz.AI.DataAccess.Abstractions.Repositories.AISearch;
using SharPaz.AI.DataAccess.Configurations;
using Microsoft.Extensions.Options;

namespace SharPaz.AI.Application.Services.AISearch;

public sealed class AISearchApiService(
    IAISearchApiRepository apiRepository,
    IAISearchRepository configurationRepository,
    IOptions<ApplicationConfiguration> applicationConfiguration) : IAISearchApiService
{
    private readonly DatabaseConfiguration _databaseConfiguration =
        applicationConfiguration.Value.DatabasesConfiguration.AISearchApiDatabaseConfiguration;
    private readonly DatabaseConfiguration _configurationDatabaseConfiguration =
        applicationConfiguration.Value.DatabasesConfiguration.AISearchDatabaseConfiguration;

    public async Task<AISearchApiDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await apiRepository.GetByIdAsync(_databaseConfiguration, id, cancellationToken);
        return entity?.ToDto();
    }

    public async Task<List<AISearchApiDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await apiRepository.GetAllAsync(_databaseConfiguration, cancellationToken);
        return entities.Select(entity => entity.ToDto()).ToList();
    }

    public async Task InsertOneAsync(AISearchApiDto entity, CancellationToken cancellationToken = default)
    {
        Validate(entity);
        if (await GetByIdAsync(entity.Id, cancellationToken) is not null)
            throw new InvalidOperationException($"An AI search API record already exists with the specified ID: {entity.Id}");
        await EnsureUniqueNameAsync(entity.Name, null, cancellationToken);
        await apiRepository.InsertOneAsync(_databaseConfiguration, entity.ToEntity(), cancellationToken);
    }

    public async Task UpdateOneAsync(AISearchApiDto entity, CancellationToken cancellationToken = default)
    {
        Validate(entity);
        var existing = await GetByIdAsync(entity.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"No AI search API record exists with the specified ID: {entity.Id}");
        await EnsureUniqueNameAsync(entity.Name, entity.Id, cancellationToken);
        entity.CreatedAt = existing.CreatedAt;
        await apiRepository.UpdateOneAsync(_databaseConfiguration, entity.ToEntity(), cancellationToken);
    }

    public async Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _ = await GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"No AI search API record exists with the specified ID: {id}");
        if ((await configurationRepository.GetByApiIdAsync(_configurationDatabaseConfiguration, id, cancellationToken)).Count != 0)
            throw new InvalidOperationException($"The AI search API record cannot be deleted while search indexes reference it: {id}");
        await apiRepository.DeleteByIdAsync(_databaseConfiguration, id, cancellationToken);
    }

    private async Task EnsureUniqueNameAsync(string name, Guid? excludedId, CancellationToken cancellationToken)
    {
        var duplicate = (await GetAllAsync(cancellationToken)).Any(api =>
            api.Id != excludedId && string.Equals(api.Name, name, StringComparison.OrdinalIgnoreCase));
        if (duplicate)
            throw new InvalidOperationException($"An AI search API record already exists with the specified name: {name}");
    }

    private static void Validate(AISearchApiDto entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentException.ThrowIfNullOrWhiteSpace(entity.Name);
        ArgumentException.ThrowIfNullOrWhiteSpace(entity.ApiType);
        if (entity.Endpoint is not null && !Uri.TryCreate(entity.Endpoint, UriKind.Absolute, out _))
            throw new ArgumentException("The API endpoint must be an absolute URI.", nameof(entity.Endpoint));
    }
}
