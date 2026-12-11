namespace SharPaz.AI.Agents.Models.AIAgent
{
    public class AIAgentModelConfigurationModel
    {
        public required string ModelId { get; set; }
        public required string ApiType { get; set; }
        public string? Endpoint { get; set; }
        public string? ApiKey { get; set; }
        public uint? ContextSize { get; set; }
    }
}