namespace SharPaz.AI.Application.Dtos.AIAgent
{
    public class AIAgentInstructionsDto
    {
        public required Guid Id { get; set; }
        public required string AgentName { get; set; }
        public required string Name { get; set; }
        public required string Text { get; set; }
        public required bool IsActive { get; set; }
        public required DateTimeOffset CreatedAt { get; set; }
    }
}