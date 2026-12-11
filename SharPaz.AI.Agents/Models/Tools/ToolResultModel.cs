namespace SharPaz.AI.Agents.Models.Tools
{
    public class ToolResultModel<T>
    {
        public required bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public T? Data { get; set; }
    }
}