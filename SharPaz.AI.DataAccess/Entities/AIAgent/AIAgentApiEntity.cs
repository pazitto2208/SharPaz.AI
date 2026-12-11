namespace SharPaz.AI.DataAccess.Entities.AIAgent
{
    public class AIAgentApiEntity : BaseEntity
    {
        public required string Name { get; set; }
        public required string ApiType { get; set; }
        public string? Endpoint { get; set; }
        public string? Key { get; set; }
    }
}