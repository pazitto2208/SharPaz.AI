namespace SharPaz.AI.Search.Configurations
{
    public class AISearchApiConfiguration
    {
        public required AISearchApiType ApiType { get; set; }
        public string? Endpoint { get; set; }
        public string? ApiKey { get; set; }
    }
}