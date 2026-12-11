using SharPaz.AI.Application.Abstractions.AISearch;
using SharPaz.AI.Application.Abstractions.AIDocument;
using SharPaz.AI.Application.Configurations;
using SharPaz.AI.DataAccess.Abstractions.Repositories.AISearch;
using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.Document.Abstractions;
using SharPaz.AI.Document.Configurations;
using SharPaz.AI.Document.Models;
using SharPaz.AI.Search.Configurations;
using SharPaz.AI.Search.Entities;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SharPaz.AI.Search.Abstractions;
using SharPaz.AI.Application.Agents;
using SharPaz.AI.Agents.Abstractions;
using SharPaz.AI.Application.Dtos.AISearch;
using SharPaz.AI.Application.Enums.AISearch;
using SharPaz.AI.Application.Mappers.AISearch;

namespace SharPaz.AI.Application.Services.AISearch
{
    public class AISearchDocumentService(
        IDocumentProcessorClient documentProcessorClient,
        IOptionsSnapshot<ApplicationConfiguration> applicationConfiguration,
        IAISearchRepository searchRepository,
        IAISearchApiService searchApiService,
        IAIDocumentApiService documentApiService,
        ISearchClient searchClient,
        IAISearchIndexingRepository aiSearchIndexingRepository,
        [FromKeyedServices(nameof(EmbeddingAgent))] IAIAgent embeddingAgent,
        ILogger<AISearchDocumentService> logger
        ) : IAISearchDocumentService
    {
        private readonly DatabaseConfiguration aiSearchIndexingDatabaseConfiguration = applicationConfiguration.Value.DatabasesConfiguration.AISearchIndexingDatabaseConfiguration;
        private readonly DatabaseConfiguration aiSearchDatabaseConfiguration = applicationConfiguration.Value.DatabasesConfiguration.AISearchDatabaseConfiguration;

        public async Task<Guid> UploadAsync(Guid searchId, string filename, Stream stream, CancellationToken cancellationToken = default)
        {
            Guid parentId = Guid.NewGuid();
            try
            {
                logger.LogInformation("Uploading source with filename: {Filename}", filename);

                await aiSearchIndexingRepository.InsertOneAsync(
                    aiSearchIndexingDatabaseConfiguration,
                    new AISearchIndexingDto()
                    {
                        Id = Guid.NewGuid(),
                        AISearchId = searchId,
                        DocumentId = parentId,
                        DocumentName = filename,
                        CreatedAt = DateTimeOffset.UtcNow,
                        Status = AISearchIndexingStatusEnum.Pending
                    }.ToEntity(),
                    cancellationToken
                );

                List<DocumentPageModel> documentPages = await ReadDocumentAsync(searchId, parentId, filename, stream, cancellationToken);
                List<DocumentPageModel> chunkedDocumentPages = await ChunkDocumentPagesAsync(searchId, parentId, filename, documentPages, cancellationToken);
                await IndexDocumentPagesAsync(searchId, parentId, filename, documentPages, chunkedDocumentPages, cancellationToken);

                await aiSearchIndexingRepository.InsertOneAsync(
                    aiSearchIndexingDatabaseConfiguration,
                    new AISearchIndexingDto()
                    {
                        Id = Guid.NewGuid(),
                        AISearchId = searchId,
                        DocumentId = parentId,
                        DocumentName = filename,
                        CreatedAt = DateTimeOffset.UtcNow,
                        Status = AISearchIndexingStatusEnum.Completed,
                        ChunkCount = chunkedDocumentPages.Count,
                        PageCount = documentPages.Count
                    }.ToEntity(),
                    cancellationToken
                );

                return parentId;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occured while indexing document with name: {DocumentName}", filename);
                await aiSearchIndexingRepository.InsertOneAsync(
                    aiSearchIndexingDatabaseConfiguration,
                    new AISearchIndexingDto()
                    {
                        Id = Guid.NewGuid(),
                        AISearchId = searchId,
                        DocumentId = parentId,
                        DocumentName = filename,
                        ErrorMessage = ex.Message,
                        CreatedAt = DateTimeOffset.UtcNow,
                        Status = AISearchIndexingStatusEnum.Error
                    }.ToEntity(),
                    cancellationToken
                );
                throw;
            }
        }

        public async Task DeleteByParentIdAsync(Guid searchId, Guid parentId, CancellationToken cancellationToken = default)
        {
            var searchConfiguration = await GetSearchConfigurationAsync(searchId, cancellationToken);
            logger.LogInformation("Deleting existing source for parentId: {parentId}", parentId);
            await searchClient.DeleteByParentIdAsync<BaseDocumentEntity>(searchConfiguration, parentId, cancellationToken);
            await aiSearchIndexingRepository.DeleteByDocumentIdAsync(aiSearchIndexingDatabaseConfiguration, searchId, parentId, cancellationToken);
            logger.LogInformation("Existing source deleted for parentId: {parentId}", parentId);
        }



        private async Task<List<DocumentPageModel>> ReadDocumentAsync(Guid searchId, Guid parentId, string documentName, Stream documentStream, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("Reading document layout for filename: {Filename}", documentName);

            await aiSearchIndexingRepository.InsertOneAsync(
                aiSearchIndexingDatabaseConfiguration,
                new AISearchIndexingDto()
                {
                    Id = Guid.NewGuid(),
                    AISearchId = searchId,
                    DocumentId = parentId,
                    DocumentName = documentName,
                    CreatedAt = DateTimeOffset.UtcNow,
                    Status = AISearchIndexingStatusEnum.Reading
                }.ToEntity(),
                cancellationToken
            );

            var documentConfiguration = await GetAIDocumentConfigurationAsync(cancellationToken);

            List<DocumentPageModel> documentPages = await documentProcessorClient.ExtractPlainAsync(
                documentStream,
                documentConfiguration,
                cancellationToken);

            await aiSearchIndexingRepository.InsertOneAsync(
                aiSearchIndexingDatabaseConfiguration,
                new AISearchIndexingDto()
                {
                    Id = Guid.NewGuid(),
                    AISearchId = searchId,
                    DocumentId = parentId,
                    DocumentName = documentName,
                    CreatedAt = DateTimeOffset.UtcNow,
                    Status = AISearchIndexingStatusEnum.Read,
                    PageCount = documentPages.Count
                }.ToEntity(),
                cancellationToken
                );

            logger.LogInformation("Document read completed for filename: {Filename}, pages count: {PagesCount}", documentName, documentPages.Count);
            return documentPages;
        }

        private async Task<List<DocumentPageModel>> ChunkDocumentPagesAsync(Guid searchId, Guid parentId, string documentName, List<DocumentPageModel> documentPages, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("Chunking document pages for document ID: {parentId}", parentId);

            await aiSearchIndexingRepository.InsertOneAsync(
                aiSearchIndexingDatabaseConfiguration,
                new AISearchIndexingDto()
                {
                    Id = Guid.NewGuid(),
                    AISearchId = searchId,
                    DocumentId = parentId,
                    DocumentName = documentName,
                    CreatedAt = DateTimeOffset.UtcNow,
                    Status = AISearchIndexingStatusEnum.Chunking,
                    PageCount = documentPages.Count
                }.ToEntity(),
                cancellationToken
            );

            List<DocumentPageModel> chunkedDocumentPages = [];

            foreach (var page in documentPages)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (page.Text.Length <= 2048)
                {
                    chunkedDocumentPages.Add(page);
                    continue;
                }

                foreach (var chunk in ChunkText(page.Text, 2048))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    chunkedDocumentPages.Add(new()
                    {
                        PageNumber = page.PageNumber,
                        Text = chunk
                    });
                }
            }

            await aiSearchIndexingRepository.InsertOneAsync(
                aiSearchIndexingDatabaseConfiguration,
                new AISearchIndexingDto()
                {
                    Id = Guid.NewGuid(),
                    AISearchId = searchId,
                    DocumentId = parentId,
                    DocumentName = documentName,
                    CreatedAt = DateTimeOffset.UtcNow,
                    Status = AISearchIndexingStatusEnum.Chunked,
                    PageCount = documentPages.Count,
                    ChunkCount = chunkedDocumentPages.Count
                }.ToEntity(),
                cancellationToken
            );

            logger.LogInformation("Document pages chunking completed for filename: {Filename}, pages count: {PagesCount}", documentName, documentPages.Count);

            return chunkedDocumentPages;
        }

        private static IEnumerable<string> ChunkText(string text, int chunkSize)
        {
            for (var offset = 0; offset < text.Length; offset += chunkSize)
            {
                var length = Math.Min(chunkSize, text.Length - offset);
                yield return text.Substring(offset, length);
            }
        }

        private async Task IndexDocumentPagesAsync(Guid searchId, Guid parentId, string documentName, List<DocumentPageModel> documentPages, List<DocumentPageModel> chunkedDocumentPages, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("Building base document entities for document: {documentName}", documentName);

            await aiSearchIndexingRepository.InsertOneAsync(
                aiSearchIndexingDatabaseConfiguration,
                new AISearchIndexingDto()
                {
                    Id = Guid.NewGuid(),
                    AISearchId = searchId,
                    DocumentId = parentId,
                    DocumentName = documentName,
                    CreatedAt = DateTimeOffset.UtcNow,
                    Status = AISearchIndexingStatusEnum.Indexing,
                    ChunkCount = chunkedDocumentPages.Count,
                    PageCount = documentPages.Count
                }.ToEntity(),
                cancellationToken
            );

            var embeddingGenerator = await embeddingAgent.GetEmbeddingGeneratorAgentAsync(cancellationToken);
            var searchConfiguration = await GetSearchConfigurationAsync(searchId, cancellationToken);
            List<BaseDocumentEntity> documents = [];
            foreach (var chunkedPage in chunkedDocumentPages)
            {
                cancellationToken.ThrowIfCancellationRequested();
                logger.LogInformation("Generating content vector for document page number: {PageNumber} of document: {documentName}", chunkedPage.PageNumber, documentName);
                var embedding = await GenerateVectorAsync(embeddingGenerator, chunkedPage.Text, searchConfiguration.VectorDimensions, cancellationToken);
                logger.LogInformation("Generated content vector for page number: {PageNumber} of document: {documentName}", chunkedPage.PageNumber, documentName);

                documents.Add(new BaseDocumentEntity
                {
                    Id = Guid.NewGuid(),
                    ParentId = parentId,
                    Name = documentName,
                    ContentVector = embedding.Vector.ToArray(),
                    Content = chunkedPage.Text,
                    PageNumber = chunkedPage.PageNumber,
                });
            }

            logger.LogInformation("Uploading new base document entities for document: {documentName}", documentName);
            await searchClient.MergeOrUploadAsync(searchConfiguration, documents, cancellationToken);
            logger.LogInformation("Upload completed for document: {documentName}", documentName);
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
            var search = await searchRepository.GetByIdAsync(aiSearchDatabaseConfiguration, searchId, cancellationToken)
                ?? throw new KeyNotFoundException($"No AI search index exists with the specified ID: {searchId}");
            var api = await searchApiService.GetByIdAsync(search.AISearchApiId, cancellationToken)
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

        private async Task<AIDocumentConfiguration> GetAIDocumentConfigurationAsync(CancellationToken cancellationToken)
        {
            var documentApi = await documentApiService.GetActiveAsync(cancellationToken)
                ?? throw new InvalidOperationException("No active AI document API is configured.");

            var documentConfiguration = new AIDocumentConfiguration
            {
                ApiConfiguration = new AIDocumentApiConfiguration
                {
                    ApiType = AIDocumentApiType.FromKey(documentApi.ApiType),
                    Endpoint = documentApi.Endpoint,
                    ApiKey = documentApi.ApiKey
                }
            };

            return documentConfiguration;
        }
    }
}