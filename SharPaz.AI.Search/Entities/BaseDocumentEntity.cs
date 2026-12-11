namespace SharPaz.AI.Search.Entities
{
    public class BaseDocumentEntity
    {
        public required Guid Id { get; set; }
        public required Guid ParentId { get; set; }
        public required string Name { get; set; }
        public required string Content { get; set; }
        public required float[] ContentVector { get; set; }
        public int? PageNumber { get; set; }
        public string? SourceUrl { get; set; }
    }
}