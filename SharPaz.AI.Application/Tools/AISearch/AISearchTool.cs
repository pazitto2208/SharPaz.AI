using SharPaz.AI.Agents.Models.Tools;
using SharPaz.AI.Application.Abstractions.AISearch;
using SharPaz.AI.Application.Dtos.AISearch;
using SharPaz.AI.Application.Enums.AISearch;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace SharPaz.AI.Application.Tools.AISearch
{
    public class AISearchTool
    {
        private readonly IAISearchService _aiSearchService;
        private readonly ILogger<AISearchTool> _logger;

        public AISearchTool
        (
            IAISearchService aiSearchService,
            ILogger<AISearchTool> logger
        )
        {
            _aiSearchService = aiSearchService;
            _logger = logger;
        }

        [Description("Lists the AI search indexes available for research. Call this first when you need to discover a valid searchId, then use that ID with SearchDocumentsAsync.")]
        public async Task<ToolResultModel<List<AISearchDto>>> ListAvailableSearchesAsync(
            CancellationToken cancellationToken = default)
        {
            try
            {
                var searches = await _aiSearchService.GetAllAsync(cancellationToken);
                return new()
                {
                    Success = true,
                    Data = searches
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error while listing available AI search indexes.");
                return new()
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                };
            }
        }

        [Description("Searches the specified AI search index for relevant passages and facts. Use for factual questions that require indexed knowledge. The searchId must be an ID from the configured AI search indexes.")]
        public async Task<ToolResultModel<List<SearchResultToolModel<SearchDocumentToolModel>>>> SearchDocumentsAsync(
            [Description("ID of the AI search index to query.")]
            Guid searchId,
            [Description("The exact search query or key semantic terms extracted from the user's request. Formulate this as a concise keyword phrase or search sentence containing names, technical terms, or core concepts, rather than a conversational question.")]
            string query,
            [Description("The maximum number of document chunks to return. Must be a positive integer between 1 and 10. Always use 5 unless the user explicitly requests a specific count.")]
            int top = 5,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var dtos = await _aiSearchService.QueryAsync(searchId, query, top, AISearchTypeEnum.Vector, cancellationToken);

                List<SearchResultToolModel<SearchDocumentToolModel>> models = dtos
                    .Select(e => new SearchResultToolModel<SearchDocumentToolModel>
                    {
                        Score = e.Score,
                        Document = new SearchDocumentToolModel
                        {
                            Id = e.Document.Id,
                            Content = e.Document.Content,
                            Name = e.Document.Name,
                            PageNumber = e.Document.PageNumber
                        }
                    })
                    .ToList();

                return new()
                {
                    Success = true,
                    Data = models
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error while searching AI search index {SearchId}.", searchId);
                return new()
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                };
            }
        }
    }

    public class SearchResultToolModel<T>
    {
        public required double Score { get; set; }
        public required T Document { get; set; }
    }

    public class SearchDocumentToolModel
    {        
        public required Guid Id { get; set; }
        public required string Name { get; set; }
        public required string Content { get; set; }
        public int? PageNumber { get; set; }
    }
}