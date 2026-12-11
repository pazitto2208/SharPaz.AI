namespace SharPaz.AI.DataAccess.Configurations
{
    public class DatabaseApiConfiguration
    {
        public required DatabaseApiType ApiType { get; set; }
        public string? ConnectionString { get; set; }
        public string? Endpoint { get; set; }
        public string? ApiKey { get; set; }
    }
}