using SharPaz.AI.Search.Entities;

namespace SharPaz.AI.Search.Models
{
    public class SearchResultModel<T> where T : BaseDocumentEntity
    {
        public required double Score { get; set; }
        public required T Document { get; set; }
    }
}