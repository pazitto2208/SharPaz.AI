namespace SharPaz.AI.DataAccess.Entities.AIAgent
{
    public class AIAgentConfigurationEntity : BaseEntity
    {
        public required string AgentName { get; set; }
        public bool IsActive { get; set; } = true;
        public required string ModelId { get; set; }
        public required Guid AIAgentApiId { get; set; }
        public uint? ContextSize { get; set; }
        public float? Temperature { get; set; }
        public float? TopP { get; set; }
        public int? MaxOutputTokens { get; set; }
        public float? PresencePenalty { get; set; }
        public int? TopK { get; set; }
    }
}