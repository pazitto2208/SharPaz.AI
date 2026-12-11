using SharPaz.AI.Search.Configurations;
using SharPaz.AI.Search.Entities;
using SharPaz.AI.Search.Models;

namespace SharPaz.AI.Search.Abstractions
{
    public interface ISearchProvider
    {
        Task<List<SearchResultModel<T>>> SearchAsync<T>(AISearchConfiguration searchConfiguration, string query, int top = 10, string[]? filters = null, CancellationToken cancellationToken = default) where T : BaseDocumentEntity;
        Task<List<SearchResultModel<T>>> SearchAsync<T>(AISearchConfiguration searchConfiguration, float[] vector, int top = 10, string[]? filters = null, CancellationToken cancellationToken = default) where T : BaseDocumentEntity;
        Task<List<SearchResultModel<T>>> SearchAsync<T>(AISearchConfiguration searchConfiguration, string query, float[] vector, int top = 10, string[]? filters = null, CancellationToken cancellationToken = default) where T : BaseDocumentEntity;
        Task MergeOrUploadAsync<T>(AISearchConfiguration searchConfiguration, IEnumerable<T> documents, CancellationToken cancellationToken = default) where T : BaseDocumentEntity;
        Task DeleteByParentIdAsync<T>(AISearchConfiguration searchConfiguration, Guid parentId, CancellationToken cancellationToken = default) where T : BaseDocumentEntity;
        Task DeleteIndexAsync(AISearchConfiguration searchConfiguration, CancellationToken cancellationToken = default);
    }
}
