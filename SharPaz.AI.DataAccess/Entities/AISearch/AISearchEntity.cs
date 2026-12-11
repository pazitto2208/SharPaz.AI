namespace SharPaz.AI.DataAccess.Entities.AISearch;

public sealed class AISearchEntity : BaseEntity
{
    public required string Name { get; set; }
    public required Guid AISearchApiId { get; set; }
    public string? Description { get; set; }
    public required int VectorDimensions { get; set; }
}
