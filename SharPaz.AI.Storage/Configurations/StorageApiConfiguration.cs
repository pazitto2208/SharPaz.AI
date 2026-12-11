namespace SharPaz.AI.Storage.Configurations
{
    public class StorageApiConfiguration
    {
        public required StorageApiType ApiType { get; set; }
        public string? Endpoint { get; set; }
        public string? ApiKey { get; set; }
        public string? ConnectionString { get; set; }
    }
}