namespace SharPaz.AI.DataAccess.Entities.AIAgent
{
    public class AIAgentInstructionsEntity : BaseEntity
    {
        public required string AgentName { get; set; }
        public required string Name { get; set; }
        public required string Text { get; set; }
        public required bool IsActive { get; set; }
    }
}