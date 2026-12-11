namespace SharPaz.AI.DataAccess.Entities.AISearch
{
    public class AISearchIndexingEntity : BaseEntity
    {
        public required Guid AISearchId { get; set; }
        public required Guid DocumentId { get; set; }
        public required string DocumentName { get; set; }
        public required string Status { get; set; }
        public int? PageCount { get; set; }
        public int? ChunkCount { get; set; }
        public string? ErrorMessage { get; set; }
    }
}