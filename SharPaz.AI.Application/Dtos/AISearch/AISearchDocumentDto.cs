namespace SharPaz.AI.Application.Dtos.AISearch
{
    public class AISearchDocumentDto
    {
        public required Guid Id { get; set; }
        public required string Name { get; set; }
        public required string Content { get; set; }
        public required float[] ContentVector { get; set; }
        public int? PageNumber { get; set; }
    }
}