using SharPaz.AI.Application.Abstractions.AISearch;
using SharPaz.AI.Application.Configurations;
using SharPaz.AI.Application.Dtos.AISearch;
using SharPaz.AI.Application.Mappers.AISearch;
using SharPaz.AI.DataAccess.Abstractions.Repositories.AISearch;
using SharPaz.AI.DataAccess.Configurations;
using Microsoft.Extensions.Options;

namespace SharPaz.AI.Application.Services.AISearch;

public sealed class AISearchIndexingService(
    IAISearchIndexingRepository repository,
    IOptions<ApplicationConfiguration> applicationConfiguration) : IAISearchIndexingService
{
    private readonly DatabaseConfiguration _databaseConfiguration =
        applicationConfiguration.Value.DatabasesConfiguration.AISearchIndexingDatabaseConfiguration;

    public async Task<AISearchIndexingDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(_databaseConfiguration, id, cancellationToken);
        return entity?.ToDto();
    }

    public async Task<List<AISearchIndexingDto>> GetAllByDocumentIdAsync(
        Guid aiSearchId,
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        var entities = await repository.GetAllByDocumentIdAsync(
            _databaseConfiguration,
            aiSearchId,
            documentId,
            cancellationToken);
        return entities.Select(entity => entity.ToDto()).ToList();
    }

    public async Task<List<AISearchIndexingDto>> GetLatestByDocumentIdAsync(
        Guid aiSearchId,
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        var entities = await repository.GetLatestByDocumentIdAsync(
            _databaseConfiguration,
            aiSearchId,
            documentId,
            cancellationToken);
        return entities.Select(entity => entity.ToDto()).ToList();
    }

    public async Task<List<AISearchIndexingDto>> GetAllLatestAsync(
        Guid aiSearchId,
        CancellationToken cancellationToken = default)
    {
        var entities = await repository.GetAllLatestAsync(_databaseConfiguration, aiSearchId, cancellationToken);
        return entities.Select(entity => entity.ToDto()).ToList();
    }

    public async Task DeleteByDocumentIdAsync(
        Guid aiSearchId,
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        if ((await GetAllByDocumentIdAsync(aiSearchId, documentId, cancellationToken)).Count == 0)
            throw new KeyNotFoundException($"No AI search indexing record exists for AI search '{aiSearchId}' and document '{documentId}'.");
        await repository.DeleteByDocumentIdAsync(_databaseConfiguration, aiSearchId, documentId, cancellationToken);
    }

}
