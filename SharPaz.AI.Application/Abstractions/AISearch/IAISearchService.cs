using SharPaz.AI.Application.Enums.AISearch;
using SharPaz.AI.Application.Dtos.AISearch;
namespace SharPaz.AI.Application.Abstractions.AISearch
{
    public interface IAISearchService 
    {
        Task<AISearchDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<List<AISearchDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task InsertOneAsync(AISearchDto entity, CancellationToken cancellationToken = default);
        Task UpdateOneAsync(AISearchDto entity, CancellationToken cancellationToken = default);
        Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<List<AISearchResultDto<AISearchDocumentDto>>> QueryAsync(Guid searchId, string query, int top = 10, AISearchTypeEnum searchType = AISearchTypeEnum.Vector, CancellationToken cancellationToken = default);
    }
}