using SharPaz.AI.Application.Abstractions.AISearch;
using SharPaz.AI.Application.Configurations;
using SharPaz.AI.Application.Dtos.AISearch;
using SharPaz.AI.Application.Mappers.AISearch;
using SharPaz.AI.Application.Enums.AISearch;
using SharPaz.AI.DataAccess.Abstractions.Repositories.AISearch;
using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.Search.Configurations;
using SharPaz.AI.Search.Entities;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SharPaz.AI.Search.Abstractions;
using SharPaz.AI.Application.Agents;
using SharPaz.AI.Agents.Abstractions;

namespace SharPaz.AI.Application.Services.AISearch
{
    public class AISearchService : IAISearchService
    {
        private readonly IAISearchRepository _searchRepository;
        private readonly DatabaseConfiguration _searchDatabaseConfiguration;
        private readonly IAISearchApiService _searchApiService;
        private readonly ISearchClient _searchClient;
        private readonly IAIAgent _embeddingAgent;
        private readonly ILogger<AISearchService> _logger;

        public AISearchService
        (
            IOptionsSnapshot<ApplicationConfiguration> applicationConfiguration,
            IAISearchRepository searchRepository,
            IAISearchApiService searchApiService,
            ISearchClient searchClient,
            [FromKeyedServices(nameof(EmbeddingAgent))] IAIAgent embeddingAgent,
            ILogger<AISearchService> logger
        )
        {
            _searchRepository = searchRepository;
            _searchDatabaseConfiguration = applicationConfiguration.Value.DatabasesConfiguration.AISearchDatabaseConfiguration;
            _searchApiService = searchApiService;
            _searchClient = searchClient;
            _embeddingAgent = embeddingAgent;
            _logger = logger;
        }


        public async Task<AISearchDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await _searchRepository.GetByIdAsync(_searchDatabaseConfiguration, id, cancellationToken);
            return entity?.ToDto();
        }

        public async Task<List<AISearchDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var entities = await _searchRepository.GetAllAsync(_searchDatabaseConfiguration, cancellationToken);
            return entities.Select(entity => entity.ToDto()).ToList();
        }

        public async Task InsertOneAsync(AISearchDto entity, CancellationToken cancellationToken = default)
        {
            if (await GetByIdAsync(entity.Id, cancellationToken) is not null)
                throw new InvalidOperationException($"An AI search index already exists with the specified ID: {entity.Id}");
            _ = await _searchApiService.GetByIdAsync(entity.AISearchApiId, cancellationToken)
                ?? throw new KeyNotFoundException($"No AI search API record exists with the specified ID: {entity.AISearchApiId}");
            await _searchRepository.InsertOneAsync(_searchDatabaseConfiguration, entity.ToEntity(), cancellationToken);
        }

        public async Task UpdateOneAsync(AISearchDto entity, CancellationToken cancellationToken = default)
        {
            var existing = await GetByIdAsync(entity.Id, cancellationToken)
                ?? throw new KeyNotFoundException($"No AI search index exists with the specified ID: {entity.Id}");
            _ = await _searchApiService.GetByIdAsync(entity.AISearchApiId, cancellationToken)
                ?? throw new KeyNotFoundException($"No AI search API record exists with the specified ID: {entity.AISearchApiId}");
            entity.CreatedAt = existing.CreatedAt;
            entity.VectorDimensions = existing.VectorDimensions;
            await _searchRepository.UpdateOneAsync(_searchDatabaseConfiguration, entity.ToEntity(), cancellationToken);
        }

        public async Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var search = await GetByIdAsync(id, cancellationToken)
                ?? throw new KeyNotFoundException($"No AI search index exists with the specified ID: {id}");
            var searchConfiguration = await GetSearchConfigurationAsync(id, cancellationToken);
            await _searchClient.DeleteIndexAsync(searchConfiguration, cancellationToken);
            await _searchRepository.DeleteByIdAsync(_searchDatabaseConfiguration, id, cancellationToken);
            _logger.LogInformation("Deleted AI search index {SearchId} and its indexed documents.", search.Id);
        }

        public async Task<List<AISearchResultDto<AISearchDocumentDto>>> QueryAsync(Guid searchId, string query, int top = 10, AISearchTypeEnum searchType = AISearchTypeEnum.Vector, CancellationToken cancellationToken = default)
        {
            if (top <= 0) throw new ArgumentOutOfRangeException(nameof(top), "Top must be greater than zero.");
            var searchConfiguration = await GetSearchConfigurationAsync(searchId, cancellationToken);

            _logger.LogInformation("Querying AI search index {SearchId} with search type: {SearchType}, top: {Top}", searchId, searchType, top);

            float[] vector = [];

            if (searchType == AISearchTypeEnum.Vector || searchType == AISearchTypeEnum.Hybrid)
            {
                _logger.LogInformation("Generating vector for query: {Query}", query);

                var embeddingGenerator = await _embeddingAgent.GetEmbeddingGeneratorAgentAsync(cancellationToken);
                var embedding = await GenerateVectorAsync(embeddingGenerator, query, searchConfiguration.VectorDimensions, cancellationToken);
                vector = embedding.Vector.ToArray();
                _logger.LogInformation("Generated vector for query: {Query}", query);
            }

            _logger.LogInformation("Executing search with search type: {SearchType}", searchType);
            var results = searchType switch
            {
                AISearchTypeEnum.Text => await _searchClient.SearchAsync<BaseDocumentEntity>(searchConfiguration, query, top, cancellationToken: cancellationToken),
                AISearchTypeEnum.Vector => await _searchClient.SearchAsync<BaseDocumentEntity>(searchConfiguration, vector, top, cancellationToken: cancellationToken),
                AISearchTypeEnum.Hybrid => await _searchClient.SearchAsync<BaseDocumentEntity>(searchConfiguration, query, vector, top, cancellationToken: cancellationToken),
                _ => throw new NotSupportedException($"Search type {searchType} is not supported.")
            };

            _logger.LogInformation("Search results obtained: {ResultsCount}", results.Count);

            return results.Select(result => new AISearchResultDto<AISearchDocumentDto>
            {
                Score = result.Score,
                Document = new AISearchDocumentDto
                {
                    Id = result.Document.Id,
                    Name = result.Document.Name,
                    Content = result.Document.Content,
                    ContentVector = result.Document.ContentVector,
                    PageNumber = result.Document.PageNumber
                }
            }).ToList();
        }

        private static async Task<Embedding<float>> GenerateVectorAsync(IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator, string text, int vectorDimensions, CancellationToken cancellationToken = default)
        {
            Embedding<float>? embedding = await embeddingGenerator.GenerateAsync(
                text,
                new EmbeddingGenerationOptions { Dimensions = vectorDimensions },
                cancellationToken) 
                ?? throw new InvalidOperationException("The embedding generator returned no embedding.");
                
            if (embedding.Dimensions != vectorDimensions)
            {
                throw new InvalidOperationException($"The generated embedding has {embedding.Dimensions} dimensions, but the search index requires {vectorDimensions}.");
            }

            return embedding;
        }

        private async Task<AISearchConfiguration> GetSearchConfigurationAsync(Guid searchId, CancellationToken cancellationToken)
        {
            var search = await _searchRepository.GetByIdAsync(_searchDatabaseConfiguration, searchId, cancellationToken)
                ?? throw new KeyNotFoundException($"No AI search index exists with the specified ID: {searchId}");
            var api = await _searchApiService.GetByIdAsync(search.AISearchApiId, cancellationToken)
                ?? throw new InvalidOperationException($"The AI search API associated with index '{search.Name}' no longer exists.");

            return new AISearchConfiguration
            {
                IndexName = search.Name,
                VectorDimensions = search.VectorDimensions,
                ApiConfiguration = new AISearchApiConfiguration
                {
                    ApiType = AISearchApiType.FromKey(api.ApiType),
                    Endpoint = api.Endpoint,
                    ApiKey = api.ApiKey
                }
            };
        }
    }
}