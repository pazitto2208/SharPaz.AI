namespace SharPaz.AI.Application.Dtos.AIAgent
{
    public class AIAgentApiDto
    {
        public required Guid Id { get; set; }
        public required string Name { get; set; }
        public required string ApiType { get; set; }
        public string? Endpoint { get; set; }
        public string? Key { get; set; }
        public required DateTimeOffset CreatedAt { get; set; }
    }
}