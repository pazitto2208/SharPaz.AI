namespace SharPaz.AI.Application.Dtos.AIAgent
{
    public class AIAgentConfigurationDto
    {
        public required Guid Id { get; set; }
        public required string AgentName { get; set; }
        public required bool IsActive { get; set; }
        public required string ModelId { get; set; }
        public required Guid AIAgentApiId { get; set; }
        public uint? ContextSize { get; set; }
        public float? Temperature { get; set; }
        public float? TopP { get; set; }
        public int? MaxOutputTokens { get; set; }
        public float? PresencePenalty { get; set; }
        public int? TopK { get; set; }
        public required DateTimeOffset CreatedAt { get; set; }
    }
}