namespace SharPaz.AI.DataAccess.Configurations
{
    public class DatabaseConfiguration
    {
        public string? TableName { get; set; }
        public required DatabaseApiConfiguration ApiConfiguration { get; set; }
    }
}