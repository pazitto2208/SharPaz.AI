using SharPaz.AI.Application.Abstractions.AIDocument;
using SharPaz.AI.Application.Configurations;
using SharPaz.AI.Application.Dtos.AIDocument;
using SharPaz.AI.Application.Mappers.AIDocument;
using SharPaz.AI.DataAccess.Abstractions.Repositories.AIDocument;
using SharPaz.AI.DataAccess.Configurations;
using Microsoft.Extensions.Options;

namespace SharPaz.AI.Application.Services.AIDocument;

public sealed class AIDocumentApiService(
    IAIDocumentApiRepository apiRepository,
    IOptions<ApplicationConfiguration> applicationConfiguration) : IAIDocumentApiService
{
    private readonly DatabaseConfiguration _databaseConfiguration =
        applicationConfiguration.Value.DatabasesConfiguration.AIDocumentApiDatabaseConfiguration;

    public async Task<AIDocumentApiDto?> GetActiveAsync(CancellationToken cancellationToken = default) =>
        (await apiRepository.GetActiveAsync(_databaseConfiguration, cancellationToken))?.ToDto();

    public async Task<AIDocumentApiDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await apiRepository.GetByIdAsync(_databaseConfiguration, id, cancellationToken);
        return entity?.ToDto();
    }

    public async Task<List<AIDocumentApiDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await apiRepository.GetAllAsync(_databaseConfiguration, cancellationToken);
        return entities.Select(entity => entity.ToDto()).ToList();
    }

    public async Task InsertOneAsync(AIDocumentApiDto entity, CancellationToken cancellationToken = default)
    {
        Validate(entity);
        if (await GetByIdAsync(entity.Id, cancellationToken) is not null)
            throw new InvalidOperationException($"An AI document API record already exists with the specified ID: {entity.Id}");
        await apiRepository.InsertOneAsync(_databaseConfiguration, entity.ToEntity(), cancellationToken);
    }

    public async Task UpdateOneAsync(AIDocumentApiDto entity, CancellationToken cancellationToken = default)
    {
        Validate(entity);
        var existing = await GetByIdAsync(entity.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"No AI document API record exists with the specified ID: {entity.Id}");
        entity.CreatedAt = existing.CreatedAt;
        await apiRepository.UpdateOneAsync(_databaseConfiguration, entity.ToEntity(), cancellationToken);
    }

    public async Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _ = await GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"No AI document API record exists with the specified ID: {id}");
        await apiRepository.DeleteByIdAsync(_databaseConfiguration, id, cancellationToken);
    }

    private static void Validate(AIDocumentApiDto entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentException.ThrowIfNullOrWhiteSpace(entity.Name);
        ArgumentException.ThrowIfNullOrWhiteSpace(entity.ApiType);
        if (entity.Endpoint is not null && !Uri.TryCreate(entity.Endpoint, UriKind.Absolute, out _))
            throw new ArgumentException("The API endpoint must be an absolute URI.", nameof(entity.Endpoint));
    }
}
