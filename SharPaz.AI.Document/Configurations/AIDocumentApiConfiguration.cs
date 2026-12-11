namespace SharPaz.AI.Document.Configurations
{
    public class AIDocumentApiConfiguration
    {
        public required AIDocumentApiType ApiType { get; set; }
        public string? Endpoint { get; set; }
        public string? ApiKey { get; set; }
    }
}