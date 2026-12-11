using Microsoft.Extensions.DependencyInjection;
using SharPaz.AI.Search.Configurations;
using SharPaz.AI.Search.Entities;
using SharPaz.AI.Search.Models;
using Microsoft.Extensions.Logging;
using SharPaz.AI.Search.Abstractions;

namespace SharPaz.AI.Search.Services
{
    public class SearchClient : ISearchClient
    {
        private readonly ILogger<SearchClient> _logger;
        private readonly IServiceProvider _serviceProvider;

        public SearchClient
        (
            ILogger<SearchClient> logger,
            IServiceProvider serviceProvider
        )
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        public Task MergeOrUploadAsync<T>(AISearchConfiguration searchConfiguration, IEnumerable<T> documents, CancellationToken cancellationToken = default) where T : BaseDocumentEntity
        {
            cancellationToken.ThrowIfCancellationRequested();
            _logger.LogInformation("Starting merge or upload for search with API type: {ApiType}.", searchConfiguration.ApiConfiguration.ApiType.ServiceKey);
            var searchProvider = GetSearchProvider(searchConfiguration);
            var result = searchProvider.MergeOrUploadAsync(searchConfiguration, documents, cancellationToken);
            _logger.LogInformation("Completed merge or upload for search with API type: {ApiType}.", searchConfiguration.ApiConfiguration.ApiType.ServiceKey);
            return result;
        }

        public async Task<List<SearchResultModel<T>>> SearchAsync<T>(AISearchConfiguration searchConfiguration, string query, int top = 10, string[]? filters = null, CancellationToken cancellationToken = default) where T : BaseDocumentEntity
        {
            _logger.LogInformation("Starting search for query '{Query}' with API type: {ApiType}.", query, searchConfiguration.ApiConfiguration.ApiType.ServiceKey);
            var searchProvider = GetSearchProvider(searchConfiguration);
            var result = await searchProvider.SearchAsync<T>(searchConfiguration, query, top, filters, cancellationToken);
            _logger.LogInformation("Completed search for query '{Query}' with API type: {ApiType}.", query, searchConfiguration.ApiConfiguration.ApiType.ServiceKey);
            return result;
        }

        public async Task<List<SearchResultModel<T>>> SearchAsync<T>(AISearchConfiguration searchConfiguration, float[] vector, int top = 10, string[]? filters = null, CancellationToken cancellationToken = default) where T : BaseDocumentEntity
        {
            _logger.LogInformation("Starting search for vector with API type: {ApiType}.", searchConfiguration.ApiConfiguration.ApiType.ServiceKey);
            var searchProvider = GetSearchProvider(searchConfiguration);
            var result = await searchProvider.SearchAsync<T>(searchConfiguration, vector, top, filters, cancellationToken);
            _logger.LogInformation("Completed search for vector with API type: {ApiType}.", searchConfiguration.ApiConfiguration.ApiType.ServiceKey);
            return result;
        }

        public async Task<List<SearchResultModel<T>>> SearchAsync<T>(AISearchConfiguration searchConfiguration, string query, float[] vector, int top = 10, string[]? filters = null, CancellationToken cancellationToken = default) where T : BaseDocumentEntity
        {
            _logger.LogInformation("Starting search for query '{Query}' and vector with API type: {ApiType}.", query, searchConfiguration.ApiConfiguration.ApiType.ServiceKey);
            var searchProvider = GetSearchProvider(searchConfiguration);
            var result = await searchProvider.SearchAsync<T>(searchConfiguration, query, vector, top, filters, cancellationToken);
            _logger.LogInformation("Completed search for query '{Query}' and vector with API type: {ApiType}.", query, searchConfiguration.ApiConfiguration.ApiType.ServiceKey);
            return result;
        }
        public async Task DeleteByParentIdAsync<T>(AISearchConfiguration searchConfiguration, Guid parentId, CancellationToken cancellationToken = default) where T : BaseDocumentEntity
        {
            _logger.LogInformation("Starting delete by parentId '{parentId}' with API type: {ApiType}.", parentId, searchConfiguration.ApiConfiguration.ApiType.ServiceKey);
            var searchProvider = GetSearchProvider(searchConfiguration);
            await searchProvider.DeleteByParentIdAsync<T>(searchConfiguration, parentId, cancellationToken);
            _logger.LogInformation("Completed delete by parentId '{parentId}' with API type: {ApiType}.", parentId, searchConfiguration.ApiConfiguration.ApiType.ServiceKey);
        }

        public async Task DeleteIndexAsync(AISearchConfiguration searchConfiguration, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Starting delete index '{IndexName}' with API type: {ApiType}.", searchConfiguration.IndexName, searchConfiguration.ApiConfiguration.ApiType.ServiceKey);
            var searchProvider = GetSearchProvider(searchConfiguration);
            await searchProvider.DeleteIndexAsync(searchConfiguration, cancellationToken);
            _logger.LogInformation("Completed delete index '{IndexName}' with API type: {ApiType}.", searchConfiguration.IndexName, searchConfiguration.ApiConfiguration.ApiType.ServiceKey);
        }

        private ISearchProvider GetSearchProvider(AISearchConfiguration searchConfiguration)
        {
            var searchProviders = _serviceProvider.GetKeyedServices<ISearchProvider>(searchConfiguration.ApiConfiguration.ApiType.ServiceKey);
            var searchProvider = searchProviders.SingleOrDefault() ?? throw new NotSupportedException($"The search provider for API type '{searchConfiguration.ApiConfiguration.ApiType.ServiceKey}' is not supported.");
            return searchProvider;
        }
    }
}