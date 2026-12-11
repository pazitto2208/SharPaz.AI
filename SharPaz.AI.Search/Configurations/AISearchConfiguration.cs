namespace SharPaz.AI.Search.Configurations
{
    public class AISearchConfiguration
    {
        public required string IndexName { get; set; }
        public required int VectorDimensions { get; set; }
        public required AISearchApiConfiguration ApiConfiguration { get; set; }
    }
}